using dlpprovider.Args;
using dlpprovider.Extensions;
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

			public static async Task<string> FetchSourceUrl(string vID, CancellationToken token)
			{
				DlpArgs args = new DlpArgs().BestAudio().GetUrl().NoWarnings().UseNodeJs().QuiteMode()
				.CookieFromBrowser("firefox:lwktpwxq.Trash").UserArgs(vID);

				var d = DateTime.Now;

				var str = await dlpprovider.DlpProvider.Console(args, token);
				str = str.Split(Environment.NewLine)[0];

				var x = DateTime.Now - d;
				Debug.WriteLine(x.ToString());
				Debug.WriteLine(str);
				await File.WriteAllTextAsync("test.txt", str);
				return str;

			}
		}
	}
}
