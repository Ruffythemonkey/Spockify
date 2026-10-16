using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Spockify.Enums;
using Spockify.Extensions;
using Spockify.Helpers;
using Spockify.Interfaces;
using Spockify.Models.DBEntity;
using Spockify.ViewModels;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace Spockify.Services
{
	/// <summary>
	/// Wraper for PlayerControl and ViewModels SongEnteties
	/// </summary>
	public class SongListManagerService : INotifyPropertyChanged
	{

		#region Fields
		private DispatcherQueue _dispatcher = DispatcherQueue.GetForCurrentThread();

		private int Jumplistlength = 30;

		private PlayerControlViewModel _playerControl = App.GetService<PlayerControlViewModel>();

		/// <summary>
		/// Intervall für den Timer.
		/// </summary>
		/// <remarks>Standardwert ist 5.</remarks>
		private int _timerInterval = 5;
		private DispatcherTimer _timer;

		private LastPlayedService _lastPlayedService = App.GetService<LastPlayedService>();

		private PlaylistService _playlistService = App.GetService<PlaylistService>();

		public event PropertyChangedEventHandler? PropertyChanged;
		#endregion

		#region Propertys
		public Playlist? OldPlaylist { get; set => SetProperty(ref field, value, propChangedAction: OldPlaylistChanged); }

		public Playlist? Playlist { get; set => SetProperty(ref field, value, propChangedAction: OnPlaylistChanged, beforeAction: OnPlaylistChanging); }

		public SongEntity? OldSongEntity
		{
			get; private set => SetProperty(ref field, value,
								propChangedAction: OldEntityChanged);
		}

		public SongEntity SelectedEntity
		{
			get; set => SetProperty(ref field, value,
						beforeAction: SelectedEntityChangeing,
						propChangedAction: SelectedEntityChanged);
		} = null!;

		//nur für den Player
		public List<SongEntity> SongEntities { get; set; } = new();

		public IEnumerable<SongEntity> JumpList
		{
			get {

				var index = SongEntities.IndexOf(SelectedEntity);

				if (App.Settings.RandomPlay)
				{
					return SongEntities.Shuffle().Take(Jumplistlength);
				}
				if (App.Settings.LoopPlay)
				{
					var s = SongEntities.Skip(index + 1);
					var t = SongEntities.Take(index).Take(Jumplistlength);
					return s.Concat(t);
				}
				return SongEntities.Skip(index + 1).Take(Jumplistlength);
			}
		}
		#endregion

		#region PropertyMethodes
		private void SelectedEntityChanged()
		{



			_dispatcher
					.TryEnqueue(() =>
					{
						SelectedEntity?.State = SongEntityState.Buffering;
						JumplistChanged();
					});

			//Set new Song in LastPlaered db
			_ = _lastPlayedService.SetSongAsync(SelectedEntity);
			_ = _playerControl.SetSourceAsync();

		}

		private void OldEntityChanged()
			=> _dispatcher
			.TryEnqueue(() => OldSongEntity?.State = SongEntityState.Idle);

		private void SelectedEntityChangeing()
			=> OldSongEntity = SelectedEntity;

		private void OldPlaylistChanged()
		=> OldPlaylist?.IsPlaying = false;

		private void OnPlaylistChanging()
		=> OldPlaylist = Playlist;

		private void OnPlaylistChanged()
		=> Playlist?.IsPlaying = true;

		#endregion

		#region Methodes
		public void MediaButtonExchange(SongEntity entity)
		{

			if (Equals(SelectedEntity, entity))
			{
				_playerControl.PlayPauseCommand.Execute(null);
			}
			else if (SongEntities.FirstOrDefault(x => Equals(entity, x)) is SongEntity item)
			{
				SelectedEntity = item;
			}
			else if (ISongViewModelByFrame.Get() is ISongViewModel model)
			{
				Playlist = model._Playlist;
				SongEntities.ClearAndAddRange(model.SongEntities);
				SelectedEntity = entity;
			}
		}

		public async Task PlaylistButtonExchange(Playlist playlist)
		{

			if (!playlist.HasItems) return;

			if (Equals(playlist, Playlist))
			{
				_playerControl.PlayPauseCommand.Execute(null);
			}
			else
			{
				Playlist = playlist;
				if (ISongViewModelByFrame.Get() is ISongViewModel model && Equals(playlist, model._Playlist))
				{
					SelectedEntity = model.SongEntities.First();
				}
				else
				{
					var songs = await VirtualSortetSongList(playlist);
					SongEntities.ClearAndAddRange(songs);
					SelectedEntity = SongEntities.First();
				}
			}
		}

		public void ExchangeView()
		{
			if (ISongViewModelByFrame.Get() is ISongViewModel model
			&& model.SongEntities.FindWithIndex(x => Equals(x, SelectedEntity)) is (int, SongEntity) song)
			{
				SelectedEntity.ItemIndex = song.Item.ItemIndex;
				model.SongEntities[song.Index] = SelectedEntity;

				SongEntities.ClearAndAddRange(model.SongEntities);
				JumplistChanged();
			}

		}

		private void SetProperty<T>(ref T field, T value,
		Action? propChangedAction = null,
		Action? alwayRun = null,
		Action? beforeAction = null,
		[CallerMemberName] string propName = "")
		{

			if (!Equals(field, value))
			{
				beforeAction?.Invoke();
				field = value;
				propChangedAction?.Invoke();
				PropertyChanged?.Invoke(this, new(propName));
			}
			alwayRun?.Invoke();
		}

		public SongListManagerService()
		{
			InfoServiceCopyExtension.CopyToExchahged += InfoServiceCopyExtension_CopyToExchahged;
			App.Settings.PropertyChanged += Settings_PropertyChanged;

			//init timer
			_timer = new() { Interval = TimeSpan.FromSeconds(_timerInterval) };
			_timer.Tick += _timer_Tick;
			_timer.Start();

			//start last playable song
			_ = StartupLastPlayered();
		}

		private async Task StartupLastPlayered()
		{
			var song = await _lastPlayedService.GetLastPlayedAsync();
			if (!string.IsNullOrWhiteSpace(song?.SongEntity?.VideoId))
			{
				if (_playlistService.GetPlaylistById(song.SongEntity.PlaylistId) is Playlist playlist)
				{
					Playlist = playlist;
					var songs = await VirtualSortetSongList(playlist);
					SongEntities.ClearAndAddRange(songs);
				}
				_playerControl._player.LoadingPosition = song.PlayeredTime;
			
				SelectedEntity = song!.SongEntity;

			}
		}

		//Timer for Update lastplayerd Time
		private void _timer_Tick(object? sender, object e)
		{
			if (SelectedEntity?.State == SongEntityState.Playing)
			{
				_ = _lastPlayedService.UpdateTimeStampAsync(_playerControl._player.Postion);
			}
		}

		private void Settings_PropertyChanged(object? sender, PropertyChangedEventArgs e)
		{
			if (e.PropertyName == nameof(App.Settings.LoopPlay) || e.PropertyName == nameof(App.Settings.RandomPlay))
			{
				if (SelectedEntity is SongEntity)
				{
					JumplistChanged();
				}
			}
		}

		private async void InfoServiceCopyExtension_CopyToExchahged(object? sender, Playlist e)
		{

			if (!Equals(e, Playlist))
			{
				return;
			}

			//is In View, we have auto change from ObservableSongEntityList
			if (ISongViewModelByFrame.Get() is ISongViewModel model && Equals(e, model._Playlist))
			{
				return;
			}

			List<SongEntity> sList = await VirtualSortetSongList(e);

			var idx = sList.FindWithIndex(x => Equals(x, SelectedEntity));
			if (idx != null)
			{
				SelectedEntity.ItemIndex = idx.Value.Item.ItemIndex;
				sList[idx.Value.Index] = SelectedEntity;
			}
			SongEntities.ClearAndAddRange(sList);
			JumplistChanged();

		}

		private static async Task<List<SongEntity>> VirtualSortetSongList(Playlist e)
			=> await App.GetService<SongEntityService>().SortedSongEntitiesAsync(e);

		private void JumplistChanged() => PropertyChanged?.Invoke(this, new(nameof(JumpList)));
		#endregion
	}
}
