using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;

/// <summary>
/// Block based cached stream using HTTP Range requests.
/// This is a synchronous implementation intended as a starting point for
/// StreamMediaInput.
/// </summary>
public sealed class RangeCachedStream : Stream
{
	private readonly HttpClient _client;
	private readonly string _url;
	private readonly int _blockSize;
	private readonly Dictionary<long, byte[]> _blocks = new();

	private long _position;
	private long _length = -1;
	private long _downloadedBytes;

	private string _filepath;
	public RangeCachedStream(string url,string filepath, HttpClient? client = null, int blockSize = 1024 * 1024)
	{
		_url = url;
		_client = client ?? new HttpClient();
		_blockSize = blockSize;
		_filepath = filepath;
		//// Try to determine content length.
		try
		{
			using var req = new HttpRequestMessage(HttpMethod.Head, _url);
			using var resp = _client.Send(req);
			if (resp.Content.Headers.ContentLength is long len)
				_length = len;
		}
		catch
		{
			//ignored
		}
	}

	private byte[] GetBlock(long blockIndex)
	{
		if (_blocks.TryGetValue(blockIndex, out var cached))
			return cached;

		long start = blockIndex * _blockSize;
		long end = start + _blockSize - 1;

		using var req = new HttpRequestMessage(HttpMethod.Get, _url);
		req.Headers.Range = new RangeHeaderValue(start, end);

		using var resp = _client.Send(req);
		resp.EnsureSuccessStatusCode();

		byte[] data = resp.Content.ReadAsByteArrayAsync().GetAwaiter().GetResult();

		if (_length < 0 && resp.Content.Headers.ContentRange?.Length != null)
			_length = resp.Content.Headers.ContentRange.Length.Value;

		_blocks[blockIndex] = data;

		_downloadedBytes += data.Length;

		//When FileWrite is Ready
		if (_downloadedBytes >= _length && !string.IsNullOrEmpty(_filepath))
		{
			byte[] result = new byte[(int)_length];

			int offset = 0;

			foreach (var block in _blocks.OrderBy(x => x.Key))
			{
				Buffer.BlockCopy(block.Value, 0, result, offset, block.Value.Length);
				offset += block.Value.Length;
			}

			File.WriteAllBytes(_filepath, result);
		}
		return data;
	}

	public override int Read(byte[] buffer, int offset, int count)
	{
		if (_length >= 0 && _position >= _length)
			return 0;

		int totalRead = 0;

		while (count > 0)
		{
			long blockIndex = _position / _blockSize;
			int blockOffset = (int)(_position % _blockSize);

			byte[] block = GetBlock(blockIndex);

			int available = block.Length - blockOffset;
			if (available <= 0)
				break;

			int toCopy = Math.Min(available, count);

			Buffer.BlockCopy(block, blockOffset, buffer, offset, toCopy);

			offset += toCopy;
			count -= toCopy;
			totalRead += toCopy;
			_position += toCopy;

			if (block.Length < _blockSize)
				break;
		}

		return totalRead;
	}

	public override long Seek(long offset, SeekOrigin origin)
	{
		_position = origin switch
		{
			SeekOrigin.Begin => offset,
			SeekOrigin.Current => _position + offset,
			SeekOrigin.End when _length >= 0 => _length + offset,
			_ => throw new NotSupportedException()
		};

		if (_position < 0)
			_position = 0;

		return _position;
	}

	public override bool CanRead => true;
	public override bool CanSeek => true;
	public override bool CanWrite => false;

	public override long Length
	{
		get {
			if (_length < 0)
				throw new NotSupportedException("Content length unknown.");
			return _length;
		}
	}

	public override long Position
	{
		get => _position;
		set => _position = value;
	}

	public override void Flush() { }
	public override void SetLength(long value) => throw new NotSupportedException();
	public override void Write(byte[] buffer, int offset, int count) => throw new NotSupportedException();

	protected override void Dispose(bool disposing)
	{
		if (disposing)
			_client.Dispose();

		base.Dispose(disposing);
	}
}
