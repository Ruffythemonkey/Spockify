using Microsoft.EntityFrameworkCore;
using Spockify.Extensions;
using Spockify.Helpers;
using Spockify.Models.DBEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Spockify.Services
{
	public class SongEntityService(IDbContextFactory<SpockifyDbContext> dbFactory)
	{


		public async Task UpdateSortOrder(IList<SongEntity> entities)
		{
			using var db = await dbFactory.CreateDbContextAsync();
			db.SongEntities.UpdateRange(entities);
			await db.SaveChangesAsync();
		}

		private async Task<List<SongEntity>> SongEntitiesAsync(Playlist playlist)
		{
			try
			{
				using var db = await dbFactory.CreateDbContextAsync();
				//Load from db
				return await db.SongEntities
				.Where(x => x.PlaylistId == playlist.Id).ToListAsync();
			}
			catch (Exception ex)
			{
				ex.UiErrorMessage();
				return [];
			}
		}

		public async Task<List<SongEntity>> SortedSongEntitiesAsync(Playlist playlist)
		=> (await SongEntitiesAsync(playlist)).SongOrder(playlist.SortDirection, playlist.Sorting);

		public async Task<HashSet<string>> AllSongEntitiesVIdAsync()
		{
			using var db = await dbFactory.CreateDbContextAsync();
			return await db.SongEntities.Select(x=> x.VideoId).ToHashSetAsync();
		}

	}
}
