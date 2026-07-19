using dlpprovider.Args;
using dlpprovider.Extensions;
using Microsoft.WindowsAppSDK.Runtime;
using Spockify.Helpers;
using Spockify.Models.DBEntity;
using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace Spockify.Extensions
{
	public static class AppPlayerExtensions
	{
		extension(AppPlayer)
		{
			public static string SourceString(SongEntity entity) => $"https://music.youtube.com/watch?v={entity.VideoId}";

			public static string SourceString(string vID) => $"https://music.youtube.com/watch?v={vID}";

			public static async Task<string> FetchSourceUrl(string vID, CancellationToken token)
			{
				DlpArgs args = new DlpArgs().BestAudio().GetUrl().NoWarnings().UseNodeJs().QuiteMode()
				.DownloadUrl(SourceString(vID));

				if (!string.IsNullOrEmpty(App.Settings.CookieBrowserProfile))
				{
					args.CookieFromBrowser(App.Settings.CookieBrowserProfile);
				}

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
}
