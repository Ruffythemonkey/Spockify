using dlpprovider.Args;
using dlpprovider.Exceptions;
using dlpprovider.Extensions;
using System;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;


namespace Spockify.Services
{
	public class SongCachingService
	{
		const int maxRetries = 50;

		private string SourceString(string vID) => $"https://music.youtube.com/watch?v={vID}";

		public async Task<Stream> GetCache(string vID, CancellationToken token)
		{
			string file = Path.Combine(AppPaths.FolderSongCaching, $"{vID}.cache");
			if (File.Exists(file))
			{
				return File.OpenRead(file);
			}

			string req = await FetchSourceUrl(vID, token);
			return new RangeCachedStream(req, file, App.Http(), token);


		}


		private async Task<string> CheckFileAsync(string req, DlpArgs args, CancellationToken token)
		{
			using HttpClient httpClient = App.Http();
			int waitingTime = 4000;

			for (int i = 0; i < maxRetries; i++)
			{
				if (i > 0 && i % 3 == 0)
				{
					req = await FetchSourceUrlInternal(args, token);
				}
				using var resp = await httpClient.GetAsync(
					req,
					HttpCompletionOption.ResponseHeadersRead,
					token);

				if (resp.IsSuccessStatusCode)
					return req;

				await Task.Delay(waitingTime, token);
				waitingTime += 4000;
			}
			throw new HttpRequestException("Server is not releasing the song");
		}

		private async Task<string> FetchSourceUrl(string vID, CancellationToken token)
		{
			DlpArgs args = new DlpArgs().BestAudio().GetUrl().NoWarnings().UseNodeJs().QuiteMode()
			.UserArgs($"--user-agent \"{AppPaths.UserAgent}\"")
			.DownloadUrl(SourceString(vID));

			try
			{
				var ret = await FetchSourceUrlInternal(args, token);
				ret = await CheckFileAsync(ret, args, token);
				return ret;
			}
			catch (DlpException ex)
			{
				if (ex.Message.Contains("--cookies") && !string.IsNullOrEmpty(App.Settings.CookieBrowserProfile))
				{
					args.CookieFromBrowser(App.Settings.CookieBrowserProfile);
					var req = await FetchSourceUrlInternal(args, token);
					req = await CheckFileAsync(req, args, token);
					return req;
				}
				else
				{
					throw;
				}
			}
			catch (Exception)
			{
				throw;
			}
		}

		private async Task<string> FetchSourceUrlInternal(DlpArgs args, CancellationToken token)
		{
			var d = DateTime.Now;
			var str = await dlpprovider.DlpProvider.Console(args, token);
			str = str.Split(Environment.NewLine)[0];
			var x = DateTime.Now - d;
			Debug.WriteLine(x.ToString());
			Debug.WriteLine(str);
			return str;
		}
	}
}
