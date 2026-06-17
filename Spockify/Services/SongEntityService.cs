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
		public ObservableListSongEntity SongEntities { get; } = [];

		private async Task ClearCollection()
		{
			await Task.Run(() =>
			{
				App.MainWindow.DispatcherQueue.TryEnqueue(() => SongEntities.Clear());
			});
		}

		public async Task FillCollection(IEnumerable<SongEntity> songEntities)
		{
			await ClearCollection();
			await Task.Run(() =>
			{
				App.MainWindow.DispatcherQueue.TryEnqueue(() =>
				{
					foreach (var item in songEntities)
					{
						SongEntities.Add(item);
					}
				});
			});
		}

		public async Task SortAsync()
		{
			try
			{
				var db = await dbFactory.CreateDbContextAsync();
				await InternalSort();

				db.SongEntities.UpdateRange(SongEntities);
				await db.SaveChangesAsync();
			}
			catch (Exception)
			{
			}
		}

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

		/// <summary>
		/// Sort the Internal Observable and Send PropChange
		/// </summary>
		/// <returns></returns>
		private async Task InternalSort()
		{
			await Task.Run(() =>
			{
				App.MainWindow.DispatcherQueue.TryEnqueue(() =>
				{
					foreach (var (item, index) in SongEntities.Select((item, index) => (item, index + 1)))
					{
						item.SortOrder = index;
						item.ItemIndex = index;
						//item.PropChange();
					}
				});
			});
		}

	}
}
