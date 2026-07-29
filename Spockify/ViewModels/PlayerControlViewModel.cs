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
	public partial class PlayerControlViewModel(SongCachingService songCaching) : BaseViewModel
	{

		public readonly AppPlayer _player = new();

		private CancellationTokenSource _cts = new();


		public ObservableCollection<SongEntity> VirtualSequenz = new();

		private void PlayerStatusChanged(object? sender, PropertyChangedEventArgs e)
		{
			if (e.PropertyName == nameof(AppPlayer.State))
			{
				SongListManager.SelectedEntity?.MediaButtonState = PlayerStatusWrapper(_player.State);

				//play next when Song Ended
				if (_player.State == VLCState.Ended) NextPlay();
			}
		}

		private void NextPlay(int next = 1)
		{

			if (SongListManager.SelectedEntity is SongEntity selectedSong)
			{

				var idx = SongListManager.SongEntities.IndexOf(SongListManager.SelectedEntity);
				var Item = SongListManager.SongEntities.ElementAtOrDefault( idx + next);
				//<-- when end of Playlist reach

				if (Data.LoopPlay && Item is default(SongEntity))
				{
					Item = SongListManager.SongEntities.FirstOrDefault();
				}

				//if (Data.RandomPlay)
				//{
				//	Item = SongListManager.SongEntities.Shuffle().First();
				//}

				if (Item is SongEntity song) SongListManager.SelectedEntity = song;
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

		partial void OnPreviewOpenChanged(bool value)
		{

		}

		[ObservableProperty]
		public partial bool PreviewOpen { get; set; } = false;


		[RelayCommand]
		private void PlayPause() => _player.TogglePlay();

		[RelayCommand]
		private void UiNextPlay() => NextPlay();

		[RelayCommand]
		private void UiPreviousPlay() => NextPlay(-1);

		[RelayCommand]
		public void SetAudioDevice(AudioOutputDevice device)
		{
			_player._mediaPlayer.SetOutputDevice(device.DeviceIdentifier);
			Data.AudioOutputDevice = device.DeviceIdentifier;
		}

		public async Task SetSourceAsync()
		{
			await PlayerInitialisation();
		}

		private async Task PlayerInitialisation()
		{
			await _cts.CancelAsync();
			_cts = new();

			try
			{
				_player.PropertyChanged -= PlayerStatusChanged;
				_player.Stop();


				var stream = await songCaching.GetCache(SongListManager.SelectedEntity.VideoId, _cts.Token);

				await _player.SetSourceStream(stream);
				_player.PropertyChanged += PlayerStatusChanged;

				//Analitycs
				await App.Analytics.AddAnalysticsCountAsync(SongListManager.SelectedEntity.Artist);
				

			}
			catch (OperationCanceledException)
			{
			}
			catch (Exception ex)
			{
				ex.UiErrorMessage();
				_dispatcher.TryEnqueue(()=>
				SongListManager.SelectedEntity.MediaButtonState = MediaButtonState.Idle);
			}
		}

	}
}
