using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.WinUI;
using Spockify.Controls.MediaButton;
using Spockify.Models;
using Spockify.Models.DBEntity;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Windows.Media.Playback;
using Spockify.Extensions;
using Spockify.Services;
using Spockify.Helpers;
using LibVLCSharp.Shared;

namespace Spockify.ViewModels
{
	public partial class PlayerControlViewModel(SongCachingService songCaching) : BaseViewModel
	{

		public readonly AppMediaPlayer2 _player = new();

		private CancellationTokenSource _cts = new();

		private void PlayerStatusChanged(object? sender, PropertyChangedEventArgs e)
		{
			if (e.PropertyName == nameof(AppMediaPlayer2.State))
			{
				SongEntity?.MediaButtonState = PlayerStatusWrapper(_player.State);
			}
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
		public partial Playlist Playlist { get; set; } = null!;

		[ObservableProperty]
		public partial SongEntity SongEntity { get; set; } = null!;

		[RelayCommand]
		private void PlayPause() => _player.TogglePlay();

		public async Task SetSource(SongEntity songEntity)
		{

			if (!ItemsValueStateCheck(songEntity))
				return;

			await _cts.CancelAsync();
			_cts = new();

			try
			{
				_player.PropertyChanged -= PlayerStatusChanged;
				_player._mediaPlayer.Stop();

				

				await _dispatcher.EnqueueAsync(() =>
					{
						SongEntity?.MediaButtonState = MediaButtonState.Idle;
						SongEntity = songEntity;
						SongEntity.MediaButtonState = MediaButtonState.Buffering;

					}).ConfigureAwait(true);


				string url = await songCaching.GetCache(songEntity.VideoId, _cts.Token);
			
			

				_player.SetSource(new(url));
				_player.PropertyChanged += PlayerStatusChanged;
				_player.Play();

			}
			catch (OperationCanceledException)
			{
			}
			catch (Exception)
			{
				SongEntity.MediaButtonState = MediaButtonState.Idle;
			}
		}

		private bool ItemsValueStateCheck(SongEntity songEntity)
		{
			if (Equals(songEntity, SongEntity))
			{
				if (SongEntity.MediaButtonState == MediaButtonState.Buffering)
					return false;

				_player.TogglePlay();
				return false;
			}

			return true;
		}



		public void SetSongMediaButtonStatus(IList<SongEntity> entities)
		{
			if (SongEntity is null) return;
			var se = entities.FirstOrDefault(x => x.Equals(SongEntity));
			if (se is not null)
			{
				se.MediaButtonState = SongEntity.MediaButtonState;
				SongEntity = null!; //for SetProperty Equal Check bypass
				SongEntity = se;
			}
		}

	}
}
