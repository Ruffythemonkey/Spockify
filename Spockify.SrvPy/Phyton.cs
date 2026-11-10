using Spockify.SrvPy.Helpers;
using System.IO.Compression;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace Spockify.SrvPy;

public class Phyton
{
	public static readonly string InstallDir = System.IO.LocalDataAppPath.LocalDataFile("python-embed");
	const string RecentUrl = "https://www.python.org/ftp/python/index-windows-recent.json";
	const string FullUrl = "https://www.python.org/ftp/python/index-windows.json";

	static readonly Regex EmbedRegex = new(
	@"/python-\d+\.\d+\.\d+-embeddable-amd64\.zip$",
	RegexOptions.IgnoreCase | RegexOptions.Compiled);

	public static bool IsInstalled() =>
		File.Exists(Path.Combine(InstallDir, "python.exe")) &&
		Directory.EnumerateFiles(InstallDir, "python*.dll").Any();

	public static async Task<string?> FindLatestEmbedUrl(HttpClient? http = null)
	{
		var json = await Client.WithClient<string>(http, async client =>
		{
			var req = await client.GetAsync(FullUrl);
			req.EnsureSuccessStatusCode();
			return await req.Content.ReadAsStringAsync();
		});

		using var doc = JsonDocument.Parse(json);

		return doc.RootElement.GetProperty("versions")
			.EnumerateArray()
			.Where(v => v.TryGetProperty("url", out var u) &&
						EmbedRegex.IsMatch(u.GetString() ?? ""))
			.Select(v => new
			{
				Url = v.GetProperty("url").GetString()!,
				Sort = v.GetProperty("sort-version").GetString()!
			})
			.Where(v => !Regex.IsMatch(v.Sort, "[a-zA-Z]"))   // keine Vorabversionen
			.Where(v => Version.TryParse(v.Sort, out _))
			.OrderBy(v => Version.Parse(v.Sort))
			.LastOrDefault()?.Url;
	}

	public static async Task DownloadAndExtract(HttpClient? http = null, string? url = null)
	{
		//if url null search auto latest
		url ??= await FindLatestEmbedUrl(http) ?? throw new InvalidOperationException("Keine Embed-URL gefunden.");
		var tempZip = Path.Combine(Path.GetTempPath(), $"python-embed-{Guid.NewGuid():N}.zip");

		try
		{
			await using var net = await Client.WithClient<Stream>(http, async client =>
			{
				var req = await client.GetAsync(url);
				req.EnsureSuccessStatusCode();
				return await req.Content.ReadAsStreamAsync();
			});

			await using (var file = File.Create(tempZip))
				await net.CopyToAsync(file);

			Directory.CreateDirectory(InstallDir);
			ZipFile.ExtractToDirectory(tempZip, InstallDir, overwriteFiles: true);
		}
		finally
		{
			if (File.Exists(tempZip)) File.Delete(tempZip);
		}
	}

	static void Remove()
	{
		if (IsInstalled())
			Directory.Delete(InstallDir, true);
	}

	public static async Task ReInstall(HttpClient? client = null, string? url = null)
	{
		Remove();
		await DownloadAndExtract(client, url);
	}


}