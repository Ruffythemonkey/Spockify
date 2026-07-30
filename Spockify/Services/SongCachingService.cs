using dlpprovider.Args;
using dlpprovider.Exceptions;
using dlpprovider.Extensions;
using LibVLCSharp.Shared;
using Spockify.Extensions;
using Spockify.Models.DBEntity;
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

		public async Task<Stream> GetCache(string vID, CancellationToken token)
		{
			string file = Path.Combine(AppPaths.FolderSongCaching, $"{vID}.cache");
			if (File.Exists(file))
			{
				return File.OpenRead(file);
			}

			string req = await FetchSourceUrl(vID, token);

			//TODO: Mal Abwarten  
			//await CheckFileAsync(req, token);

			return new RangeCachedStream(req, file, App.Http());
		}

		private static async Task CheckFileAsync(string req, CancellationToken token)
		{
			using HttpClient httpClient = App.Http();

			for (int i = 0; i < maxRetries; i++)
			{
				using var resp = await httpClient.GetAsync(
					req,
					HttpCompletionOption.ResponseHeadersRead,
					token);

				if (resp.IsSuccessStatusCode)
					return;

				await Task.Delay(1000, token);
			}
			throw new HttpRequestException("Server is not releasing the song");
		}

		private string SourceString(string vID) => $"https://music.youtube.com/watch?v={vID}";

		private async Task<string> FetchSourceUrl(string vID, CancellationToken token)
		{
			DlpArgs args = new DlpArgs().BestAudio().GetUrl().NoWarnings().UseNodeJs().QuiteMode()
			.DownloadUrl(SourceString(vID));

			try
			{
				return await FetchSourceUrlInternal(args, token);
			}
			catch (DlpException ex)
			{
				if (ex.Message.Contains("--cookies") && !string.IsNullOrEmpty(App.Settings.CookieBrowserProfile))
				{
					args.CookieFromBrowser(App.Settings.CookieBrowserProfile);
					var req = await FetchSourceUrlInternal(args, token);
					await CheckFileAsync(req, token);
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
