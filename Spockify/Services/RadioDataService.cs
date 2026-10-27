using Microsoft.EntityFrameworkCore;
using Spockify.Extensions;
using Spockify.Models.DBEntity;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace Spockify.Services
{

	public class RadioDataServiceItemChanged
	{

		public RadioDataServiceItemChanged(SongEntity entity, Operation operation)
		{
			this.SongEntity = entity;
			this.Value = operation;
		}
		public enum Operation
		{
			Add,
			Remove
		}
		public SongEntity SongEntity = null!;
		public Operation Value;
	}

	public class RadioDataService(IDbContextFactory<SpockifyDbContext> dbContext)
	{

		public HashSet<string> StringsUrl = new();
		public ObservableCollection<SongEntity> RadioStations { get; } = new();
		private bool _isLoaded;

		public async Task LoadRadiosFromDbAsync()
		{
			if (_isLoaded) return;
			_isLoaded = true;

			await using SpockifyDbContext db = await dbContext.CreateDbContextAsync();
			var ret = await db.SongEntities
			.Where(x => x.PlaylistId == AppIds._radioId)
			.ToListAsync();

			App.MainWindow.DispatcherQueue.TryEnqueue(() => Add(ret));
		}

		private void Add(List<SongEntity> songs)
		{
			foreach (var item in songs)
				if (StringsUrl.Add(item.VideoId))
					RadioStations.Add(item);
		}

		private void Add(SongEntity entity)
		=> Add([entity]);

		public async Task AddRadioToDbAsync(SongEntity entity)
		{
			try
			{
				await using SpockifyDbContext db = await dbContext.CreateDbContextAsync();

				await db.AddAsync(entity);
				await db.SaveChangesAsync();
				App.MainWindow.DispatcherQueue.TryEnqueue(() => Add(entity));

			}
			catch (Exception ex)
			{
				ex.UiErrorMessage();
			}
		}

		public async Task RemoveRadioFromDbAsync(SongEntity entity)
		{
			try
			{
				await using SpockifyDbContext db = await dbContext.CreateDbContextAsync();
				var item = await db.SongEntities.FirstOrDefaultAsync(x => x.VideoId == entity.VideoId);
				if (item is null) return;

				db.SongEntities.Remove(item);
				await db.SaveChangesAsync();
				App.MainWindow.DispatcherQueue.TryEnqueue(() => Remove(item));
			}
			catch (Exception ex)
			{
				ex.UiErrorMessage();
			}
		}

		private void Remove(SongEntity item)
		{
			if (StringsUrl.Remove(item.VideoId))
			{
				RadioStations.Remove(item);
			}
		}

		public bool IsItemExist(SongEntity entity)
			=> IsItemExist(entity.VideoId);

		public bool IsItemExist(string url)
			=> StringsUrl.Contains(url);
	}
}
