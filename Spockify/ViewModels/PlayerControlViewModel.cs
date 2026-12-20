using CommunityToolkit.Mvvm.Input;
using LibVLCSharp.Shared;
using LibVLCSharp.Shared.Structures;
using Spockify.Enums;
using Spockify.Extensions;
using Spockify.Helpers;
using Spockify.Models.DBEntity;
using Spockify.Services;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Spockify.ViewModels
{
	public partial class PlayerControlViewModel(SongCachingService songCaching) : BaseViewModel
	{

		public readonly AppPlayer _player = App.GetService<AppPlayer>();

		private CancellationTokenSource _cts = new();

		public ObservableCollection<SongEntity> VirtualSequenz = new();

		private void PlayerStatusChanged(object? sender, PropertyChangedEventArgs e)
		{
			if (e.PropertyName == nameof(AppPlayer.State))
			{
				SongListManager.SelectedEntity?.State = PlayerStatusWrapper(_player.State);
				SongListManager.Playlist?.IsPlaying =
				_player.State == VLCState.Playing
				|| _player.State == VLCState.Opening
				|| _player.State == VLCState.Stopped
				? true : false;

				//play next when Song Ended
				if (_player.State == VLCState.Ended) NextPlay();
			}
		}

		private void NextPlay(int next = 1)
		{
			if (SongListManager.SelectedEntity is SongEntity selectedSong)
			{
				SongEntity? item;

				if (next == 1)
				{
					item = SongListManager.JumpList.FirstOrDefault();
				}
				else
				{
					var idx = SongListManager.SongEntities
						.IndexOf(selectedSong);

					item = SongListManager.SongEntities
						.ElementAtOrDefault(idx + next);
				}

				if (item is SongEntity song) SongListManager.MediaButtonExchange(song);
			}
		}

		public override void OnInitialization()
		{
			_player.Volume = Data.Volume;
			_player._mediaPlayer.SetOutputDevice(App.Settings.AudioOutputDevice);
		}

		private SongEntityState PlayerStatusWrapper(VLCState state)
		{
			return state switch
			{
				VLCState.Playing => SongEntityState.Playing,
				VLCState.Buffering => SongEntityState.Buffering,
				VLCState.Opening => SongEntityState.Buffering,
				VLCState.Stopped => SongEntityState.Buffering,
				VLCState.NothingSpecial => SongEntityState.Buffering,
				VLCState.Paused => SongEntityState.Idle,
				VLCState.Ended => SongEntityState.Idle,
				VLCState.Error => SongEntityState.Idle,
				_ => SongEntityState.Idle
			};
		}


		[RelayCommand]
		private void PlayPause()
		{
			if(SongListManager?.SelectedEntity?.State == SongEntityState.Idle
			&& Uri.TryCreate(SongListManager.SelectedEntity.VideoId,UriKind.Absolute,out _))
			{
				_ = PlayerInitUrlAsync();
			}else
			_player.TogglePlay();
		}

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
			await _cts.CancelAsync();
			_cts = new();

			try
			{
				await _player.ReleaseResources();
				_player.PropertyChanged -= PlayerStatusChanged;

				if (!await PlayerInitUrlAsync())
					await PlayerInitStreamAsync();

				_player.PropertyChanged += PlayerStatusChanged;
			}
			catch (Exception ex) when (ex is not OperationCanceledException)
			{
				ex.UiErrorMessage();
				_dispatcher.TryEnqueue(() =>
				SongListManager.SelectedEntity.State = SongEntityState.Idle);
			}
		}

		private async Task<bool> PlayerInitUrlAsync()
		{
			try
			{
				if (Uri.TryCreate(SongListManager.SelectedEntity.VideoId, UriKind.Absolute, out var url))
					await _player.SetSourceUrlAsync(url);

				return url is not null;
			}
			catch (Exception)
			{
				throw;
			}
		}

		private async Task PlayerInitStreamAsync()
		{
			try
			{
				var stream = await songCaching.GetCache(SongListManager.SelectedEntity.VideoId, _cts.Token);
				await _player.SetSourceStreamAsync(stream);

				//Analitycs
				await App.Analytics.AddAnalysticsCountAsync(SongListManager.SelectedEntity.Artist);
			}
			catch (Exception)
			{
				throw;
			}
		}



	}
}
