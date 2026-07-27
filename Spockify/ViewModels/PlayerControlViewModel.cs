using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.WinUI;
using LibVLCSharp.Shared;
using LibVLCSharp.Shared.Structures;
using Spockify.Controls.MediaButton;
using Spockify.Enums;
using Spockify.Extensions;
using Spockify.Helpers;
using Spockify.Models;
using Spockify.Models.DBEntity;
using Spockify.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Spockify.ViewModels
{
	public partial class PlayerControlViewModel(SongCachingService songCaching, SongEntityService songEntityService) : BaseViewModel
	{

		public readonly AppPlayer _player = new();

		private CancellationTokenSource _cts = new();
		
		public IQueryable<SongEntity> Entities
		{
			get {
				//TODO: this can produced a stuck in the Ui
				SetEntitiesQueryable().GetAwaiter().GetResult();
				return field;
			}
			set;
		} = null!;

		public ObservableCollection<SongEntity> VirtualSequenz = new();
		
		private void PlayerStatusChanged(object? sender, PropertyChangedEventArgs e)
		{
			if (e.PropertyName == nameof(AppPlayer.State))
			{
				SongEntity?.MediaButtonState = PlayerStatusWrapper(_player.State);

				//play next when Song Ended
				if (_player.State == VLCState.Ended) _ = NextPlay();
			}
		}

		private async Task NextPlay(int next = 1)
		{
			//await SetEntitiesQueryable();

			if (SongEntity is not null)
			{
				//TODO: Wenn ein Song von der Suche kommt und SongEnitys in der Suche gelöscht werden Dann
				//Song Entity null	
				var query = Entities.ToList();
				var idx = SongEntity.ItemIndex;

				var Item = query.FirstOrDefault(x => x.ItemIndex == idx + next);
				//<-- when end of Playlist reach

				if (Data.LoopPlay && Item is null)
				{
					Item = query.FirstOrDefault();
				}

				if (Data.RandomPlay)
				{
					Item = query.Shuffle().First();
				}

				if (Item is SongEntity song) await SetSourceHardAsync(song);
			}
		}

		private async Task SetEntitiesQueryable()
		{
			if (Playlist is not null)
			{
				if (ISongViewModelByFrame.Get(Playlist) is ICollection<SongEntity> songs)
					Entities = songs.AsQueryable();
				//Is Object in View
				else
					Entities = await songEntityService.SongEntitiesUiSortetAsync(Playlist);
				//Is Object not in View
			}
		}

		public override void OnInitialization()
		{
			_player.Volume = Data.Volume;
			_player._mediaPlayer.SetOutputDevice(App.Settings.AudioOutputDevice);

		}

		private MediaButtonState PlayerStatusWrapper(VLCState state)
		{
			return state switch
			{
				VLCState.Buffering => MediaButtonState.Buffering,
				VLCState.Playing => MediaButtonState.Playing,
				VLCState.Opening => MediaButtonState.Buffering,
				VLCState.Paused => MediaButtonState.Idle,
				VLCState.Ended => MediaButtonState.Idle,
				_ => MediaButtonState.Idle
			};
		}

		[ObservableProperty]
		public partial Playlist? Playlist { get; set; } = null;

		[ObservableProperty]
		public partial SongEntity SongEntity { get; set; } = null!;

		[RelayCommand]
		private void PlayPause() => _player.TogglePlay();

		[RelayCommand]
		private async Task UiNextPlay() => await NextPlay();

		[RelayCommand]
		private async Task UiPreviousPlay() => await NextPlay(-1);

		[RelayCommand]
		public void SetAudioDevice(AudioOutputDevice device)
		{
			_player._mediaPlayer.SetOutputDevice(device.DeviceIdentifier);
			Data.AudioOutputDevice = device.DeviceIdentifier;
		}

		private async Task SetSourceHardAsync(SongEntity songEntity)
			=> await PlayerInitialisation(songEntity);

		public async Task SetSourceAsync(SongEntity songEntity)
		{
			//cache Queryable
			Entities = ISongViewModelByFrame.Get()!.SongEntities.AsQueryable()!;
			if (!ItemsValueStateCheck(songEntity))
				return;
			await PlayerInitialisation(songEntity);
		}

		private async Task PlayerInitialisation(SongEntity songEntity)
		{
			await _cts.CancelAsync();
			_cts = new();

			try
			{
				_player.PropertyChanged -= PlayerStatusChanged;
				_player.Stop();

				await _dispatcher.EnqueueAsync(() =>
				{
					SongEntity?.MediaButtonState = MediaButtonState.Idle;
					SongEntity = songEntity;
					SongEntity.MediaButtonState = MediaButtonState.Buffering;

				});

				var stream = await songCaching.GetCache(songEntity.VideoId, _cts.Token);

				await _player.SetSourceStream(stream);
				_player.PropertyChanged += PlayerStatusChanged;

				//Analitycs
				await App.Analytics.AddAnalysticsCountAsync(songEntity.Artist);

			}
			catch (OperationCanceledException)
			{
			}
			catch (Exception ex)
			{
				ex.UiErrorMessage();
				SongEntity.MediaButtonState = MediaButtonState.Idle;
				SongEntity = null!;
			}
		}

		private bool ItemsValueStateCheck(SongEntity songEntity)
		{

			//Set Playlist is Song in a Playlist
			Playlist = App
			.GetService<PlaylistService>()
			.Playlists
			.FirstOrDefault(x => x.Id == songEntity.PlaylistId);

			if (Equals(songEntity, SongEntity))
			{
				if (SongEntity.MediaButtonState == MediaButtonState.Buffering)
					return false;

				_player.TogglePlay();
				return false;
			}

			return true;
		}

		public void SetSongMediaButtonStatus(IList<SongEntity> entities, StatusFindMode mode)
		{
			if (SongEntity is null) return;

			var se = mode switch
			{
				StatusFindMode.ById => entities.FirstOrDefault(x => x.Equals(SongEntity)),
				StatusFindMode.ByVideoId => entities.FirstOrDefault(x => x.VideoId == SongEntity.VideoId),
				_ => throw new("Status not found")
			};

			if (se is not null)
			{
				se.MediaButtonState = SongEntity.MediaButtonState;
				SongEntity = null!; //for SetProperty Equal Check bypass
				SongEntity = se;
			}
		}
	}
}
