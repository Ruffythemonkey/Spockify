using System.Threading;
using System.Threading.Tasks;
using Spockify.Extensions;
using System.IO;
using System.Net.Http;
using LibVLCSharp.Shared;


namespace Spockify.Services
{
	public class SongCachingService
	{

		private HttpClient http = new();
		public async Task<Stream> GetCache(string vID, CancellationToken token)
		{
			string file = LocalDataAppPath.LocalDataFile($"data/cache/{vID}.cache");
			if (File.Exists(file))
			{
				return File.OpenRead(file);
			}

			string req = await AppPlayerExtensions.FetchSourceUrl(vID, token);

			while (true)
			{
				using var resp = await http.GetAsync(new System.Uri(req), HttpCompletionOption.ResponseHeadersRead, token);
				if (resp.IsSuccessStatusCode) break;
				await Task.Delay(100);
			}

			return new RangeCachedStream(req, file);
		}
	}
}
