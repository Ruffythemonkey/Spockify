using Spockify.SrvPy.Helpers;

namespace Spockify.SrvPy
{
	public static class YtDlpManager
	{
		private const string SHA2 = "https://github.com/yt-dlp/yt-dlp/releases/latest/download/SHA2-512SUMS";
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
		public static async Task<bool> EnsureLatestAsync(HttpClient? http = null, CancellationToken ct = default)
		{

			var targetDir = Path.Combine(Phyton.InstallDir, "yt-dlp");
			Directory.CreateDirectory(targetDir);

			string exePath = Path.Combine(targetDir, "yt-dlp");

			if (!Phyton.IsInstalled())
			{
				await Phyton.DownloadAndExtract(http);
			}


			var latest = await Client
			.WithClient<Dictionary<string, string>>
			(http, async client => await GetLatestVersionAsync(client, ct));

			if (latest.TryGetValue("yt-dlp", out var shaStr)
			&& File.Exists(exePath)
			&& Helpers.ChecksumUtil
			.GetChecksum(Helpers.HashingAlgoTypes.SHA512, exePath) == shaStr)
			{
				return false;
			}

			// Erst in .tmp laden, damit eine kaputte Datei die alte nicht ersetzt
			string tmpPath = exePath + ".tmp";

			await Client.WithClient<bool>(http, async client =>
			{
				using var resp = await client.GetAsync(DownloadUrl, HttpCompletionOption.ResponseHeadersRead, ct);
				resp.EnsureSuccessStatusCode();
				await using var net = await resp.Content.ReadAsStreamAsync(ct);
				await using var file = File.Create(tmpPath);
				await net.CopyToAsync(file, ct);
				return true;
			}); // hier sind net und file bereits geschlossen

			// Checksum der frisch geladenen Datei prüfen
			if (latest.TryGetValue("yt-dlp", out var expected))
			{
				var actual = ChecksumUtil.GetChecksum(HashingAlgoTypes.SHA512, tmpPath);
				if (!actual.Equals(expected, StringComparison.OrdinalIgnoreCase))
				{
					File.Delete(tmpPath);
					throw new InvalidDataException("Checksum von yt-dlp stimmt nicht überein.");
				}
			}

			File.Move(tmpPath, exePath, overwrite: true);
			return true;


		}

		private static async Task<Dictionary<string, string>> GetLatestVersionAsync(HttpClient http, CancellationToken ct)
		{
			var req = await http.GetAsync(SHA2, ct);
			req.EnsureSuccessStatusCode();

			Dictionary<string, string> results = new();
			var str = await req.Content.ReadAsStreamAsync(ct);

			using StreamReader builder = new(str);

			string? line;
			while ((line = builder.ReadLine()) != null)
			{
				ct.ThrowIfCancellationRequested();

				line = line.Trim();
				if (line.Length == 0)
					continue;

				int separatorIndex = line.IndexOf(' ');
				if (separatorIndex <= 0)
					continue;

				string hash = line.Substring(0, separatorIndex);
				string fileName = line.Substring(separatorIndex).Trim().TrimStart('*');

				if (fileName.Length > 0)
					results[fileName] = hash.ToUpper();
			}
			return results;
		}
	}
}
