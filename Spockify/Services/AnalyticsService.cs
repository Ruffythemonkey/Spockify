using escsoft.YoutubeMusic.Data;
using Microsoft.EntityFrameworkCore;
using Spockify.Extensions;
using Spockify.Models;
using Spockify.Models.DBEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spockify.Services
{
	public class AnalyticsService
	{
		private readonly IDbContextFactory<SpockifyDbContext> _dbFactory;

		public AnalyticsService(IDbContextFactory<SpockifyDbContext> dbContextFactory)
		{
			this._dbFactory = dbContextFactory;
		}

		private Task<SpockifyDbContext> _dbAsync => _dbFactory.CreateDbContextAsync();

		public async Task AddAnalysticsCountAsync(string artistName)
		{
			try
			{

				using var db = await _dbAsync;
				var updated = await db.Analytics
					.Where(x => x.Artist == artistName)
					.ExecuteUpdateAsync(x => x.SetProperty(s => s.Count, s => s.Count + 1));

				if (updated == 0)
				{
					await db.Analytics.AddAsync(new Analytics
					{
						Artist = artistName,
						Count = 1
					});

					await db.SaveChangesAsync();
				}

			}
			catch (Exception ex)
			{

				ex.UiErrorMessage();
			}
		}

		public async Task<List<SongEntity>> GetMoastWantedAsync()
		{
			try
			{

				var ret = new List<SongEntity>();

				using var db = await _dbAsync;

				var best = await db.Analytics.Where(x => x.Count >= 5).ToListAsync();

				if (best.Count < 2)
				{
					return await FromTagsAsync();
				}

				var first = WeightedRandom(best);

				ret.AddRange(await FromArtistAsync(first));

				best.Remove(first);
				var second = WeightedRandom(best);
				ret.AddRange(await FromArtistAsync(second));

				return ret.Shuffle().ToList();

			}
			catch (Exception ex)
			{

				ex.UiErrorMessage();
				return [];
			}

		}

		private async Task<List<SongEntity>> FromArtistAsync(Analytics first)
		{
			using var http = App.Http();
			List<YTEndpointData> Artist = new();
			List<YTEndpointData> Randoms = new();

			YTRequestData data = null!;

			while (data == null || data.CanNext)
			{
				if (data != null)
				{
					data = await escsoft.YoutubeMusic.Youtubebei.FetchDataAsync(data, http);
				}
				else
				{
					data = await escsoft.YoutubeMusic.Youtubebei.FetchDataAsync(first.Artist, http);
				}


				foreach (var item in data.YTEndpoints)
				{
					if (item.artist == first.Artist)
						Artist.Add(item);
					else
						Randoms.Add(item);
				}
				
				if (Artist.Count >= 10 && Randoms.Count >= 10)
				{
					break;
				}
			}

			var ret = new List<SongEntity>();

			Artist.AddRange(Randoms);

			foreach (var item in Artist)
			{
				ret.Add(new(item));
			}

			return ret;
		}

		private async Task<List<SongEntity>> FromTagsAsync()
		{
			List<SongEntity> ret = new();
			using var http = App.Http();
			foreach (var item in RandomTags().ToList())
			{
				var req = await escsoft.YoutubeMusic.Youtubebei.FetchDataAsync(item, http);
				foreach (var item1 in req.YTEndpoints)
				{
					ret.Add(new SongEntity(item1));
				}
			}
			return ret;
		}

		private static Analytics WeightedRandom(IReadOnlyList<Analytics> items)
		{
			double totalWeight = items.Sum(x => Math.Sqrt(x.Count));

			double r = Random.Shared.NextDouble() * totalWeight;

			foreach (var item in items)
			{
				r -= Math.Sqrt(item.Count);

				if (r <= 0)
					return item;
			}

			return items[^1];
		}

		private string[] RandomTags()
		{
			var tags = App.Settings.Tags;

			if (tags.Count <= 2)
				return tags.ToArray();

			List<string> result = new(2);

			while (result.Count < 2)
			{
				string tag = tags[Random.Shared.Next(tags.Count)];

				if (!result.Contains(tag))
					result.Add(tag);
			}

			return result.ToArray();
		}

	}
}
