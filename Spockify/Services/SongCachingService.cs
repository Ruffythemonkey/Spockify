using System.Threading;
using System.Threading.Tasks;
using Spockify.Extensions;
using System.IO;

namespace Spockify.Services
{
	public class SongCachingService
	{

		public async Task<Stream> GetCache(string vID, CancellationToken token)
		{
			string file = LocalDataAppPath.LocalDataFile($"data/cache/{vID}.cache");
			if (File.Exists(file))
			{
				return File.OpenRead(file);
			}

			string req = await AppPlayerExtensions.FetchSourceUrl(vID, token);
			return new RangeCachedStream(req, file);
		}
	}
}
