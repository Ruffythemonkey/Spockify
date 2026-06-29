using Spockify.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Spockify.Extensions;
using System.Net.Http;
using System.Linq;

namespace Spockify.Services
{
	public class SongCachingService
	{
		private Dictionary<string, string> _cache = new();

		public async Task<string> GetCache(string vID, CancellationToken token)
		{
			if (_cache.TryGetValue(vID, out var value))
			{
				//Todo: Http Check
				try
				{
					using HttpClient http = new();
					var resp = await http.GetAsync(value, HttpCompletionOption.ResponseHeadersRead, token);
					resp.EnsureSuccessStatusCode();
					return value;
				}
				catch(OperationCanceledException)
				{
					throw;
				}
				catch (Exception)
				{
				}
			}

			string req = await AppPlayerExtensions.FetchSourceUrl(vID, token);
			
			_cache.Add(vID, req);
			return req;
		}

	}
}
