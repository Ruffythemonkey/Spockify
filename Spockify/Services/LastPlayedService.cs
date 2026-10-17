using Microsoft.EntityFrameworkCore;
using Microsoft.UI.Xaml;
using Spockify.Helpers;
using Spockify.Models.DBEntity;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Spockify.Services
{
	public class LastPlayedService
	{
		private static readonly Guid SingletonId = new("d0e19f0a-00dc-40a2-bf4f-955637293ee6");
		private IDbContextFactory<SpockifyDbContext> dbContext = App.GetService<IDbContextFactory<SpockifyDbContext>>();
		private SongListManagerService _songListManager = App.GetService<SongListManagerService>();
		private AppPlayer _player = App.GetService<AppPlayer>();
		private DispatcherTimer _timer = new() { Interval = TimeSpan.FromSeconds(5) };

		public void Init()
		{

			this._songListManager.PropertyChanged += SongListManager_PropertyChanged;
			_timer.Tick += _timer_Tick;
			_ = StartupTask();
			_timer.Start();
		}

		private void _timer_Tick(object? sender, object e)
		{
			if (_songListManager.SelectedEntity.State is Enums.SongEntityState.Playing)
			{
				_ = UpdateTimeStampAsync(_player.Postion);
			}
		}

		private async Task StartupTask()
		{
			var query = await GetLastPlayedAsync();
			if (query.SongEntity is SongEntity entity && !string.IsNullOrWhiteSpace(entity.VideoId))
			{
				//check Playlist
				await _songListManager.SetVirtualPlaylistByIdAsync(query.SongEntity.PlaylistId);
				//set Player StartTime
				_player.LoadingPosition = query.PlayeredTime;
				//set actual Object
				_songListManager.SelectedEntity = entity;
			}
		}

		private async void SongListManager_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
		{
			if (e.PropertyName == nameof(SongListManagerService.SelectedEntity))
			{
				await SetSongAsync(_songListManager.SelectedEntity);
			}
		}


		/// <summary>
		/// Aktualisiert den Zeitstempel basierend auf der aktuellen Wiedergabeposition; ist die Position ungleich
		/// TimeSpan.Zero, wird UpdateTimeStampAsync synchron ausgeführt und bis zum Abschluss blockiert.
		/// </summary>
		/// <remarks>Blockiert den aufrufenden Thread durch GetAwaiter().GetResult(), was zu Deadlocks führen kann. In
		/// asynchronen Kontexten UpdateTimeStampAsync direkt awaiten; in der asynchronen Implementierung ggf.
		/// ConfigureAwait(false) verwenden.</remarks>
		public void UpdateTimeStamp()
		{
			if (_player.Postion != TimeSpan.Zero)
			{
				UpdateTimeStampAsync(_player.Postion).GetAwaiter().GetResult();
			}
		}

		private async Task SetSongAsync(SongEntity entity)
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

		private async Task<LastPlayed> GetLastPlayedAsync()
		{
			await using SpockifyDbContext db = await dbContext.CreateDbContextAsync();
			return await GetOrCreateAsync(db);
		}

		private async Task UpdateTimeStampAsync(TimeSpan time)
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
