using dlpprovider.Args;
using dlpprovider.Exceptions;
using dlpprovider.Extensions;
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text.Encodings.Web;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;
using System.Web;

namespace Spockify.Services
{
	public class SongCachingService
	{
		private const int MaxRetries = 10;
		private const int InitialWaitMs = 2000;
		private const int MaxWaitMs = 20000;
		private readonly HttpClient _client = App.Http();

		private static bool _tmpCleaned;
		private static readonly object _cleanLock = new();

		private string SourceString(string vID) => $"https://music.youtube.com/watch?v={vID}";

		public async Task<Stream> GetCache(string vID, CancellationToken token)
		{
			CleanupTempFiles();

			string file = Path.Combine(AppPaths.FolderSongCaching, $"{vID}.cache");

			var info = new FileInfo(file);
			if (info.Exists)
			{
				if (info.Length > 0)
					return new FileStream(file, FileMode.Open, FileAccess.Read, FileShare.Read);

				// corrupt / empty cache file
				try { info.Delete(); } catch { }
			}

			//DlpArgs args = BuildArgs(vID);
			string url = await GetUrlFromServer(vID, token); //await GetUrlFromServer(token); //await FetchSourceUrl(args, token);

			return await RangeCachedStream.CreateAsync(
				url,
				file,
				_client,
				urlRefresher: ct => GetUrlFromServer(vID, ct),
				cancellationToken: token);
		}

		private async Task<string> GetUrlFromServer(string vId, CancellationToken token)
		{
			try
			{
				string option = $"http://127.0.0.1:29128/?id={vId}";
				option = string.IsNullOrWhiteSpace(App.Settings.CookieBrowserProfile)
				? option
				: option + $"&cookies={App.Settings.CookieBrowserProfile}";
				var req = await _client.GetAsync(option);
				req.EnsureSuccessStatusCode();
				var jsonString = await req.Content.ReadAsStringAsync();
				var node = JsonNode.Parse(jsonString);
				return node?["url"]?.GetValue<string>() ?? "";
			}
			catch (Exception)
			{

				throw;
			}
		}

		/// <summary>Removes leftovers of interrupted cache writes (once per app run).</summary>
		private static void CleanupTempFiles()
		{
			lock (_cleanLock)
			{
				if (_tmpCleaned) return;
				_tmpCleaned = true;
			}

			try
			{
				if (!Directory.Exists(AppPaths.FolderSongCaching)) return;

				foreach (var f in Directory.EnumerateFiles(AppPaths.FolderSongCaching, "*.tmp"))
				{
					try { File.Delete(f); } catch { }
				}
			}
			catch
			{
				// best effort
			}
		}

		private DlpArgs BuildArgs(string vID)
		{
			return new DlpArgs()
				.BestAudio()
				.GetUrl()
				.NoWarnings()
				.UseNodeJs()
				.QuiteMode()
				.UserArgs($"--user-agent \"{AppPaths.UserAgent}\"")
				.DownloadUrl(SourceString(vID));
		}

		private async Task<string> FetchSourceUrl(DlpArgs args, CancellationToken token)
		{
			try
			{
				string url = await FetchSourceUrlInternal(args, token);
				return await CheckFileAsync(url, args, token);
			}
			catch (DlpException ex) when (
				ex.Message.Contains("--cookies") &&
				!string.IsNullOrEmpty(App.Settings.CookieBrowserProfile))
			{
				args.CookieFromBrowser(App.Settings.CookieBrowserProfile);
				string url = await FetchSourceUrlInternal(args, token);
				return await CheckFileAsync(url, args, token);
			}
		}

		/// <summary>
		/// Waits until the server actually serves the file (YouTube sometimes needs a moment).
		/// Uses a 1 byte range request so no real data is transferred.
		/// </summary>
		private async Task<string> CheckFileAsync(string url, DlpArgs args, CancellationToken token)
		{
			HttpClient httpClient = _client; // shared client, must not be disposed here
			int waitingTime = InitialWaitMs;

			for (int i = 0; i < MaxRetries; i++)
			{
				token.ThrowIfCancellationRequested();

				if (i > 0 && i % 3 == 0)
					url = await FetchSourceUrlInternal(args, token);

				try
				{
					using var req = new HttpRequestMessage(HttpMethod.Get, url);
					req.Headers.Range = new RangeHeaderValue(0, 0);

					using var resp = await httpClient.SendAsync(
						req,
						HttpCompletionOption.ResponseHeadersRead,
						token);

					if (resp.IsSuccessStatusCode)
						return url;
				}
				catch (HttpRequestException)
				{
					// network hiccup, retry
				}

				await Task.Delay(waitingTime, token);
				waitingTime = Math.Min(waitingTime + 2000, MaxWaitMs);
			}

			throw new HttpRequestException("Server is not releasing the song");
		}

		private async Task<string> FetchSourceUrlInternal(DlpArgs args, CancellationToken token)
		{
			var sw = Stopwatch.StartNew();
			string output = await dlpprovider.DlpProvider.Console(args, token);
			sw.Stop();

			string url = output
				.Split('\n', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
				.FirstOrDefault() ?? string.Empty;

			if (string.IsNullOrWhiteSpace(url))
				throw new InvalidOperationException("yt-provider returned no URL.");

			Debug.WriteLine($"yt-provider resolved URL in {sw.Elapsed}");
			Debug.WriteLine(url);
			return url;
		}
	}
}