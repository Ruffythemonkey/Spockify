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
			var db = await dbFactory.CreateDbContextAsync();
			db.SongEntities.UpdateRange(entities);
			await db.SaveChangesAsync();
		}

		//public IQueryable<SongEntity> SongEntities(SongEntity entity)
		//{
		//	try
		//	{
		//		var db = dbFactory.CreateDbContext();
		//		return db.SongEntities.Where(x => x.PlaylistId == entity.PlaylistId);
		//	}
		//	catch (Exception)
		//	{

		//		return Enumerable.Empty<SongEntity>().AsQueryable();
		//	}
		//}

		//public async Task<IQueryable<SongEntity>> SongEntitiesAsync(SongEntity entity)
		//{
		//	try
		//	{
		//		var db = await dbFactory.CreateDbContextAsync();
		//		return db.SongEntities.Where(x => x.PlaylistId == entity.PlaylistId);
		//	}
		//	catch (Exception)
		//	{

		//		return Enumerable.Empty<SongEntity>().AsQueryable();
		//	}

		//}

		//public IQueryable<SongEntity> SongEntities(Playlist playlist)
		//{
		//	try
		//	{
		//		var db = dbFactory.CreateDbContext();
		//		return db.SongEntities.Where(x => x.PlaylistId == playlist.Id);
		//	}
		//	catch (Exception)
		//	{

		//		return Enumerable.Empty<SongEntity>().AsQueryable();
		//	}
		//}

		public async Task<List<SongEntity>> SongEntitiesAsync(Playlist playlist)
		{
			try
			{
				using var db = await dbFactory.CreateDbContextAsync();
				//Load from db
				return await db.SongEntities
				.Where(x => x.PlaylistId == playlist.Id).ToListAsync();
			}
			catch (Exception)
			{
				return [];
			}
		}

		public async Task<IQueryable<SongEntity>> SongEntitiesUiSortetAsync(Playlist playlist)
			=> (await SongEntitiesAsync(playlist))
			.SongOrder(playlist.SortDirection, playlist.Sorting)
			.AsQueryable();

	}
}
