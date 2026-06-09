using Microsoft.EntityFrameworkCore;
using Spockify.Models.DBEntity;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Threading.Tasks;

namespace Spockify.Services
{
	public class SongEntityService
	{
		private readonly IDbContextFactory<SpockifyDbContext> dbFactory;

		public SongEntityService(IDbContextFactory<SpockifyDbContext> dbFactory)
		{
			this.dbFactory = dbFactory;
		}

		public ObservableCollection<SongEntity> SongEntities { get; } = [];

		public async Task LoadFromPlaylist(Playlist playlist)
			=> await LoadFromPlaylist(playlist.Id);

		public async Task LoadFromPlaylist(Guid Id)
		{
			try
			{

				var db = await dbFactory.CreateDbContextAsync();
				var req = await db.SongEntities
				.Where(x => x.PlaylistId == Id)
				.ToListAsync();

				await FillCollection(req);
			}
			catch (Exception)
			{


			}
		}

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

	}
}
