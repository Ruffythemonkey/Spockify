using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Threading;
using System.Threading.Tasks;

/// <summary>
/// Block based cached stream using HTTP Range requests.
/// Synchronous Read/Seek (for LibVLC StreamMediaInput), with background prefetch,
/// URL refresh on expiry and atomic cache file writing.
/// Create via <see cref="CreateAsync"/>.
/// </summary>
public sealed class RangeCachedStream : Stream
{
	private const int MaxRetries = 3;

	private readonly HttpClient _client;
	private readonly bool _ownsClient;
	private readonly CancellationTokenSource _cts;
	private readonly CancellationToken _token;
	private readonly Func<CancellationToken, Task<string>>? _urlRefresher;
	private readonly int _blockSize;
	private readonly string _filepath;
	private readonly Dictionary<long, byte[]> _blocks = new();
	private readonly Dictionary<long, Task<byte[]>> _inflight = new();
	private readonly object _sync = new();

	private string _url;
	private long _position;
	private long _length;
	private bool _isCached;
	private bool _disposed;

	private RangeCachedStream(
		string url,
		string filepath,
		HttpClient client,
		bool ownsClient,
		Func<CancellationToken, Task<string>>? urlRefresher,
		long length,
		int blockSize,
		CancellationToken externalToken)
	{
		_url = url;
		_filepath = filepath;
		_client = client;
		_ownsClient = ownsClient;
		_urlRefresher = urlRefresher;
		_length = length;
		_blockSize = blockSize;
		_cts = CancellationTokenSource.CreateLinkedTokenSource(externalToken);
		_token = _cts.Token;
	}

	/// <summary>
	/// Creates the stream and determines the content length (async, no blocking).
	/// </summary>
	/// <param name="urlRefresher">Optional: returns a fresh URL when the current one expired (403/404/410).</param>
	public static async Task<RangeCachedStream> CreateAsync(
		string url,
		string filepath,
		HttpClient? client = null,
		Func<CancellationToken, Task<string>>? urlRefresher = null,
		CancellationToken cancellationToken = default,
		int blockSize = 1024 * 1024)
	{
		if (string.IsNullOrWhiteSpace(url)) throw new ArgumentException("url is required", nameof(url));
		if (string.IsNullOrWhiteSpace(filepath)) throw new ArgumentException("filepath is required", nameof(filepath));
		if (blockSize <= 0) throw new ArgumentOutOfRangeException(nameof(blockSize));

		bool owns = client == null;
		client ??= new HttpClient();

		long length = -1;
		try
		{
			// Range 0-0 is more reliable than HEAD on CDNs and verifies range support.
			using var req = new HttpRequestMessage(HttpMethod.Get, url);
			req.Headers.Range = new RangeHeaderValue(0, 0);
			using var resp = await client.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, cancellationToken)
				.ConfigureAwait(false);

			if (resp.StatusCode == HttpStatusCode.PartialContent)
				length = resp.Content.Headers.ContentRange?.Length ?? -1;
			else if (resp.IsSuccessStatusCode)
				throw new NotSupportedException("Server does not support HTTP Range requests.");
		}
		catch (OperationCanceledException) { throw; }
		catch (NotSupportedException) { if (owns) client.Dispose(); throw; }
		catch
		{
			// length stays unknown, will be determined from the first block
		}

		return new RangeCachedStream(url, filepath, client, owns, urlRefresher, length, blockSize, cancellationToken);
	}

	private bool IsComplete =>
		_length >= 0 && _blocks.Count == (int)Math.Ceiling(_length / (double)_blockSize);

	private long BlockCount =>
		_length >= 0 ? (long)Math.Ceiling(_length / (double)_blockSize) : long.MaxValue;

	// ---------------------------------------------------------------- block loading

	/// <summary>Returns the block, downloading it if necessary. Caller must NOT hold _sync.</summary>
	private byte[] GetBlock(long blockIndex)
	{
		Task<byte[]> task;

		lock (_sync)
		{
			if (_blocks.TryGetValue(blockIndex, out var cached))
			{
				SchedulePrefetch(blockIndex + 1);
				return cached;
			}

			task = GetOrStartDownload(blockIndex);
		}

		byte[] data;
		try
		{
			data = task.GetAwaiter().GetResult();
		}
		catch (OperationCanceledException)
		{
			throw;
		}
		catch (Exception ex) when (ex is not IOException)
		{
			throw new IOException("Failed to download block " + blockIndex, ex);
		}

		lock (_sync)
		{
			SchedulePrefetch(blockIndex + 1);
		}

		return data;
	}

	/// <summary>Caller holds _sync.</summary>
	private Task<byte[]> GetOrStartDownload(long blockIndex)
	{
		if (_inflight.TryGetValue(blockIndex, out var existing))
			return existing;

		var task = Task.Run(() => DownloadBlockAsync(blockIndex), _token);
		_inflight[blockIndex] = task;
		return task;
	}

	/// <summary>Caller holds _sync.</summary>
	private void SchedulePrefetch(long blockIndex)
	{
		if (_disposed || blockIndex >= BlockCount) return;
		if (_blocks.ContainsKey(blockIndex) || _inflight.ContainsKey(blockIndex)) return;

		var task = GetOrStartDownload(blockIndex);
		// observe exceptions so they don't surface as unobserved task exceptions
		task.ContinueWith(t => { _ = t.Exception; }, TaskContinuationOptions.OnlyOnFaulted);
	}

	private async Task<byte[]> DownloadBlockAsync(long blockIndex)
	{
		try
		{
			long start = blockIndex * _blockSize;
			long end = start + _blockSize - 1;

			Exception? lastError = null;
			bool urlRefreshed = false;

			for (int attempt = 0; attempt < MaxRetries; attempt++)
			{
				_token.ThrowIfCancellationRequested();

				try
				{
					string url;
					lock (_sync) url = _url;

					using var req = new HttpRequestMessage(HttpMethod.Get, url);
					req.Headers.Range = new RangeHeaderValue(start, end);

					using var resp = await _client
						.SendAsync(req, HttpCompletionOption.ResponseHeadersRead, _token)
						.ConfigureAwait(false);

					if (resp.StatusCode == HttpStatusCode.RequestedRangeNotSatisfiable)
					{
						StoreBlock(blockIndex, Array.Empty<byte>());
						return Array.Empty<byte>();
					}

					// URL expired?
					if (!urlRefreshed && _urlRefresher != null &&
						(resp.StatusCode == HttpStatusCode.Forbidden ||
						 resp.StatusCode == HttpStatusCode.NotFound ||
						 resp.StatusCode == HttpStatusCode.Gone))
					{
						urlRefreshed = true;
						string fresh = await _urlRefresher(_token).ConfigureAwait(false);
						lock (_sync) _url = fresh;
						attempt--; // refreshing does not count as a failed attempt
						continue;
					}

					resp.EnsureSuccessStatusCode();

					if (resp.StatusCode != HttpStatusCode.PartialContent)
						throw new NotSupportedException("Server does not support HTTP Range requests.");

					lock (_sync)
					{
						if (_length < 0 && resp.Content.Headers.ContentRange?.Length is long total)
							_length = total;
					}

					using var stream = await resp.Content.ReadAsStreamAsync(_token).ConfigureAwait(false);
					using var ms = new MemoryStream(_blockSize);
					await stream.CopyToAsync(ms, _token).ConfigureAwait(false);
					byte[] data = ms.ToArray();

					StoreBlock(blockIndex, data);
					return data;
				}
				catch (NotSupportedException) { throw; }
				catch (OperationCanceledException) { throw; }
				catch (Exception ex)
				{
					lastError = ex;
					if (attempt < MaxRetries - 1)
						await Task.Delay(250 * (attempt + 1), _token).ConfigureAwait(false);
				}
			}

			throw new IOException("Failed to download block " + blockIndex, lastError);
		}
		finally
		{
			lock (_sync) _inflight.Remove(blockIndex);
		}
	}

	private void StoreBlock(long blockIndex, byte[] data)
	{
		bool writeCache;
		lock (_sync)
		{
			if (_disposed) return;
			_blocks[blockIndex] = data;
			writeCache = !_isCached && IsComplete;
			if (writeCache) _isCached = true; // claim, so only one writer runs
		}

		if (writeCache)
			WriteCacheFile();
	}

	private void WriteCacheFile()
	{
		string? tmp = null;
		try
		{
			KeyValuePair<long, byte[]>[] snapshot;
			lock (_sync)
				snapshot = _blocks.OrderBy(x => x.Key).ToArray();

			string? dir = Path.GetDirectoryName(_filepath);
			if (!string.IsNullOrEmpty(dir))
				Directory.CreateDirectory(dir);

			tmp = _filepath + "." + Guid.NewGuid().ToString("N") + ".tmp";

			using (var file = new FileStream(tmp, FileMode.CreateNew, FileAccess.Write, FileShare.None))
			{
				foreach (var block in snapshot)
					file.Write(block.Value, 0, block.Value.Length);
			}

			File.Move(tmp, _filepath, overwrite: true);
		}
		catch
		{
			// Caching is best effort, streaming must not fail because of it.
			lock (_sync) _isCached = false;
			try { if (tmp != null && File.Exists(tmp)) File.Delete(tmp); } catch { }
		}
	}

	// ---------------------------------------------------------------- Stream API

	public override int Read(byte[] buffer, int offset, int count)
	{
		if (buffer == null) throw new ArgumentNullException(nameof(buffer));
		if (offset < 0 || count < 0 || offset + count > buffer.Length)
			throw new ArgumentOutOfRangeException();
		if (_disposed) throw new ObjectDisposedException(nameof(RangeCachedStream));
		if (count == 0) return 0;

		int totalRead = 0;

		while (count > 0)
		{
			long pos;
			lock (_sync)
			{
				pos = _position;
				if (_length >= 0 && pos >= _length) break;
			}

			long blockIndex = pos / _blockSize;
			int blockOffset = (int)(pos % _blockSize);

			byte[] block = GetBlock(blockIndex); // blocking, but NOT inside the lock

			int available = block.Length - blockOffset;
			if (available <= 0) break;

			int toCopy = Math.Min(available, count);
			Buffer.BlockCopy(block, blockOffset, buffer, offset, toCopy);

			offset += toCopy;
			count -= toCopy;
			totalRead += toCopy;

			lock (_sync)
			{
				// only advance if nobody seeked in the meantime
				if (_position == pos)
					_position += toCopy;
				else
					break;
			}
		}

		return totalRead;
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		lock (_sync)
		{
			long newPos = origin switch
			{
				SeekOrigin.Begin => offset,
				SeekOrigin.Current => _position + offset,
				SeekOrigin.End when _length >= 0 => _length + offset,
				_ => throw new NotSupportedException()
			};

			_position = Math.Max(0, newPos);
			return _position;
		}
	}

	public override bool CanRead => true;
	public override bool CanSeek => true;
	public override bool CanWrite => false;

	public override long Length
	{
		get {
			lock (_sync)
			{
				if (_length < 0)
					throw new NotSupportedException("Content length unknown.");
				return _length;
			}
		}
	}

	public override long Position
	{
		get { lock (_sync) return _position; }
		set { lock (_sync) _position = Math.Max(0, value); }
	}

	public override void Flush() { }
	public override void SetLength(long value) => throw new NotSupportedException();
	public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();

	protected override void Dispose(bool disposing)
	{
		if (disposing && !_disposed)
		{
			lock (_sync)
			{
				_disposed = true;
				_blocks.Clear();
				_inflight.Clear();
			}

			try { _cts.Cancel(); } catch { }
			_cts.Dispose();

			if (_ownsClient)
				_client.Dispose();
		}
		base.Dispose(disposing);
	}
}