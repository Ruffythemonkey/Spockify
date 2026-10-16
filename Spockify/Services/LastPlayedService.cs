using Microsoft.EntityFrameworkCore;
using Spockify.Models.DBEntity;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Spockify.Services
{
	public class LastPlayedService(IDbContextFactory<SpockifyDbContext> dbContext)
	{
		private static readonly Guid SingletonId = new("d0e19f0a-00dc-40a2-bf4f-955637293ee6");

		public async Task<bool> IsEmptyAsync()
		{
			await using SpockifyDbContext db = await dbContext.CreateDbContextAsync();
			return await db.LastPlayeds.AnyAsync(x => x.SongEntity != null && !string.IsNullOrWhiteSpace(x.SongEntity.VideoId));
		}

		public async Task SetSongAsync(SongEntity entity)
		{
			await using var db = await dbContext.CreateDbContextAsync();
			var lp = await GetOrCreateAsync(db);

			//check if the same
			if (lp.SongEntity is SongEntity song && Equals(entity.VideoId, song.VideoId))
				return;

			lp.SongEntity = entity.ToSnapshot();
			lp.PlayeredTime = TimeSpan.FromMicroseconds(1);

			//set Playlist if empty
			if (entity.PlaylistId == Guid.Empty && lp.SongEntity != null)
				lp.SongEntity.PlaylistId = App._hpId;

			db.LastPlayeds.Update(lp);
			await db.SaveChangesAsync();
		}

		public async Task<LastPlayed> GetLastPlayedAsync()
		{
			await using SpockifyDbContext db = await dbContext.CreateDbContextAsync();
			return await GetOrCreateAsync(db);
		}

		public async Task UpdateTimeStampAsync(TimeSpan time)
		{
			await using var db = await dbContext.CreateDbContextAsync();
			var rows = await db.LastPlayeds
				.Where(x => x.Id == SingletonId)
				.ExecuteUpdateAsync(s => s.SetProperty(p => p.PlayeredTime, time));

			if (rows == 0)
				await GetOrCreateAsync(db); // Zeile existiert noch nicht, dann gibt es auch nichts zu updaten
		}

		private async Task<LastPlayed> GetOrCreateAsync(SpockifyDbContext db)
		{
			var ret = await db.LastPlayeds.FirstOrDefaultAsync(x => x.Id == SingletonId);
			if (ret is null)
			{
				ret = new LastPlayed() { Id = SingletonId };
				await db.AddAsync(ret);
				await db.SaveChangesAsync();
			}
			return ret;
		}
	}
}
