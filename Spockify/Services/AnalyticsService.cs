using escsoft.YoutubeMusic.Data;
using Microsoft.EntityFrameworkCore;
using Spockify.Extensions;
using Spockify.Models;
using Spockify.Models.DBEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Spockify.Services
{
	public class AnalyticsService
	{
		private readonly IDbContextFactory<SpockifyDbContext> _dbFactory;

		/// <summary>
		/// Die maximale Anzahl der Songs die erfasst werden sollen
		/// Ansonsten werden die mit dem kleinsten Count gelöscht
		/// </summary>
		private readonly int MaxAnaliticArtists = 20;

		/// <summary>
		/// Ab wann soll die Analyse starten
		/// </summary>
		private readonly int StartAtClick = 3;

		/// <summary>
		/// Gibt die maximale Anzahl der Artist und Random Layer an 
		/// </summary>
		private readonly int MaxLayer = 10;

		/// <summary>
		/// Maximale Songs für die Ui
		/// </summary>
		private readonly int MaxReturns = 30;

		public AnalyticsService(IDbContextFactory<SpockifyDbContext> dbContextFactory)
		{
			this._dbFactory = dbContextFactory;
		}

		private Task<SpockifyDbContext> _dbAsync => _dbFactory.CreateDbContextAsync();

		public async Task<List<Analytics>> GetAnalyticsAsync()
		{
			using var db = await _dbAsync;
			return await db.Analytics.OrderByDescending(x => x.Count).ToListAsync();
		}

		public async Task AddAnalysticsCountAsync(string artistName)
		{
			try
			{

				using var db = await _dbAsync;
				var s = artistName.Split(['&', ','], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);

				foreach (var item in s)
				{
					var updated = await db.Analytics
					.Where(x => x.Artist == item)
					.ExecuteUpdateAsync(x => x.SetProperty(s => s.Count, s => s.Count + 1));

					if (updated == 0)
					{

						if (await db.Analytics.CountAsync() >= MaxAnaliticArtists)
						{
							var last = await db.Analytics
								.OrderBy(x => x.Count)
								.AsTracking()
								.FirstAsync();
							db.Analytics.Remove(last);
						}


						await db.Analytics.AddAsync(new Analytics
						{
							Artist = item,
							Count = 1
						});

						await db.SaveChangesAsync();
					}
				}

			}
			catch (Exception ex)
			{

				ex.UiErrorMessage();
			}
		}

		/// <summary>
		/// Generated Spockify Analytics Songs
		/// </summary>
		/// <returns>SongEntitys</returns>
		public async Task<List<SongEntity>> AnalyticsGeneratedSongsAsync()
		{
			List<SongEntity> ret = new();
			using var db = await _dbAsync;

			//cached Analytics
			if ((await db.SongEntities.Where(x => x.PlaylistId == App._hpId).ToListAsync()) is var dbList
			&& dbList.Count > 0)
			{
				for (int i = 0; i < dbList.Count; i++)
				{
					dbList[i].PlaylistId = Guid.Empty;
					dbList[i].ItemIndex = i + 1;
					ret.Add(dbList[i]);
				}
				_ = HiddenGenerateAsync();
				return ret;
			}
			//new Analytics
			else
			{
				await HiddenGenerateAsync();
				dbList = await db.SongEntities.Where(x => x.PlaylistId == App._hpId).ToListAsync();

				for (int i = 0; i < dbList.Count; i++)
				{
					dbList[i].PlaylistId = Guid.Empty;
					dbList[i].ItemIndex = i + 1;
					ret.Add(dbList[i]);
				}
			}

			return ret;
		}

		private async Task HiddenGenerateAsync()
		{
			try
			{
				using var db = await _dbAsync;
				var dbList = db.SongEntities.Where(x => x.PlaylistId == App._hpId);
				db.SongEntities.RemoveRange(dbList);
				await db.SaveChangesAsync();

				var reqList = await GetMoastWantedAsync();
				foreach (var item in reqList)
				{
					item.PlaylistId = App._hpId;
				}
				await db.SongEntities.AddRangeAsync(reqList);
				await db.SaveChangesAsync();
			}
			catch (Exception ex)
			{

				ex.UiErrorMessage();
			}
		}

		private async Task<List<SongEntity>> GetMoastWantedAsync()
		{
			try
			{

				using var db = await _dbAsync;

				var clickList = await db.Analytics.Where(x => x.Count >= StartAtClick).ToListAsync();

				if (clickList.Count < 2)
				{
					return await FromTagsAsync();
				}


				List<Analytics> weightList = new();

				while (clickList.Count > 0 && weightList.Count < 3)
				{
					var weightAnalitic = WeightedRandom(clickList);
					weightList.Add(weightAnalitic);
					clickList.Remove(weightAnalitic);
				}

				// "Sia" OR "Heino" OR "Sido"
				var sString = string.Join(" OR ", weightList.Select(x => $"\"{x.Artist}\""));
				HashSet<string> matchSongsList = await db.SongEntities.Select(x => x.VideoId).ToHashSetAsync();

				var find = await FinderAsync(matchSongsList, sString);
				find = find.Shuffle().Take(MaxReturns).ToList();

				for (int i = 0; i < find.Count; i++)
				{
					find[i].ItemIndex = i + 1;
				}
				return find;

			}
			catch (Exception ex)
			{

				ex.UiErrorMessage();
				return [];
			}

		}

		private async Task<List<SongEntity>> FinderAsync(HashSet<string> matchSongsList, string sString)
		{
			using var http = App.Http();
			List<SongEntity> ret = new();
			YTRequestData? data = null;

			while ((data == null || data.CanNext) && ret.Count < MaxReturns)
			{

				data = data == null
				? data = await escsoft.YoutubeMusic.Youtubebei.FetchDataAsync(sString, http)
				: data = await escsoft.YoutubeMusic.Youtubebei.FetchDataAsync(data, http);

				ret.AddRange(data.YTEndpoints.Where(x => !matchSongsList.Contains(x.videoId)).ToSongEntitys());
			}

			return ret;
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

				//TODO: das || OrElse muss nochmal übderdacht werden
				if (Artist.Count >= MaxLayer || Randoms.Count >= MaxLayer)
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
			foreach (var tag in RandomTags().ToList())
			{
				var req = await escsoft.YoutubeMusic.Youtubebei.FetchDataAsync(tag, http);
				foreach (var item in req.YTEndpoints)
				{
					ret.Add(new SongEntity(item));
				}
			}
			return ret.Take(MaxReturns).ToList();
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

			return tags.Shuffle().Take(2).ToArray();
		}

	}
}
