using Microsoft.EntityFrameworkCore;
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
			var db = await dbFactory.CreateDbContextAsync();
			db.SongEntities.UpdateRange(entities);
			await db.SaveChangesAsync();
		}

		public async Task<List<SongEntity>> SongEntitiesFromPlaylist(Playlist playlist)
		{
			try
			{
				var db = await dbFactory.CreateDbContextAsync();
				//Load from db
				return await db.SongEntities
				.Where(x => x.PlaylistId == playlist.Id).ToListAsync();
			}
			catch (Exception)
			{
				return Enumerable.Empty<SongEntity>().ToList();
			}
		}

	}
}
