using Spockify.SrvPy;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;

namespace Spockify.SrvPy
{
	public static class YtDlpManager
	{
		private const string LatestUrl = "https://github.com/yt-dlp/yt-dlp/releases/latest";
		private const string DownloadUrl = "https://github.com/yt-dlp/yt-dlp/releases/latest/download/yt-dlp";
	

		public static bool IsInstalled()
		{
			var targetDir = Path.Combine(Phyton.InstallDir, "yt-dlp");
			string exePath = Path.Combine(targetDir, "yt-dlp");
			return File.Exists(exePath);
		}


		/// <summary>
		/// Prüft die installierte Version und lädt yt-dlp neu, falls eine neuere verfügbar ist.
		/// Gibt true zurück, wenn aktualisiert wurde.
		/// </summary>
		public static async Task<bool> EnsureLatestAsync(CancellationToken ct = default)
		{
	

			var targetDir = Path.Combine(Phyton.InstallDir, "yt-dlp");
			Directory.CreateDirectory(targetDir);

			string exePath = Path.Combine(targetDir, "yt-dlp");
			string versionFile = Path.Combine(targetDir, "yt-dlp.version");

			// Redirect NICHT automatisch folgen, wir wollen nur die Location lesen
			using var handler = new HttpClientHandler { AllowAutoRedirect = false };
			using var http = new HttpClient(handler);

			if (!Phyton.IsInstalled())
			{
				await Phyton.DownloadAndExtract(http);
			}

			http.DefaultRequestHeaders.UserAgent.ParseAdd("yt-dlp-updater/1.0");

			string latest = await GetLatestVersionAsync(http, ct);

			string? installed = File.Exists(versionFile)
				? (await File.ReadAllTextAsync(versionFile, ct)).Trim()
				: null;

			if (File.Exists(exePath) && string.Equals(installed, latest, StringComparison.Ordinal))
				return false; // aktuell, nichts zu tun

			// Download-Redirect (-> objects.githubusercontent.com) soll hier gefolgt werden
			using var dlHandler = new HttpClientHandler { AllowAutoRedirect = true };
			using var dl = new HttpClient(dlHandler);
			dl.DefaultRequestHeaders.UserAgent.ParseAdd("yt-dlp-updater/1.0");

			// Erst in .tmp laden, damit eine kaputte Datei die alte nicht ersetzt
			string tmpPath = exePath + ".tmp";
			await using (var net = await dl.GetStreamAsync(DownloadUrl, ct))
			await using (var file = File.Create(tmpPath))
			{
				await net.CopyToAsync(file, ct);
			}

			File.Move(tmpPath, exePath, overwrite: true);
			await File.WriteAllTextAsync(versionFile, latest, ct);
			return true;
		}

		private static async Task<string> GetLatestVersionAsync(HttpClient http, CancellationToken ct)
		{
			using var req = new HttpRequestMessage(HttpMethod.Head, LatestUrl);
			using var resp = await http.SendAsync(req, ct);

			if (resp.StatusCode is not (HttpStatusCode.Moved or HttpStatusCode.Found
										or HttpStatusCode.SeeOther or HttpStatusCode.TemporaryRedirect
										or HttpStatusCode.PermanentRedirect))
				throw new InvalidOperationException($"Unerwarteter Status von GitHub: {(int)resp.StatusCode}");

			var location = resp.Headers.Location
				?? throw new InvalidOperationException("Kein Location-Header im Redirect.");

			// .../releases/tag/2026.10.26  ->  "2026.10.26"
			string version = location.Segments.Last().Trim('/');
			if (string.IsNullOrWhiteSpace(version))
				throw new InvalidOperationException($"Version nicht lesbar aus: {location}");

			return version;
		}
	}
}
