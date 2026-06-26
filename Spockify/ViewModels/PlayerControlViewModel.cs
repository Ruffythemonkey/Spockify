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

namespace Spockify.ViewModels
{
	public partial class PlayerControlViewModel(SongCachingService songCaching) : BaseViewModel
	{

		public readonly AppPlayer _player = new();

		private CancellationTokenSource _cts = new();

		private void PlayerStatusChanged(object? sender, PropertyChangedEventArgs e)
		{
			if (e.PropertyName == nameof(AppPlayer.PlayerState))
			{
				SongEntity?.MediaButtonState = PlayerStatusWrapper(_player.PlayerState);
			}
		}

		private MediaButtonState PlayerStatusWrapper(MediaPlaybackState state)
		{
			return state switch
			{
				MediaPlaybackState.Buffering => MediaButtonState.Buffering,
				MediaPlaybackState.Playing => MediaButtonState.Playing,
				MediaPlaybackState.Opening => MediaButtonState.Buffering,
				MediaPlaybackState.None => MediaButtonState.Idle,
				MediaPlaybackState.Paused => MediaButtonState.Idle,
				_ => MediaButtonState.Idle
			};
		}

		[ObservableProperty]
		public partial Playlist Playlist { get; set; } = null!;

		[ObservableProperty]
		public partial SongEntity SongEntity { get; set; } = null!;

		[RelayCommand]
		private void PlayPause() => _player.Toggle();

		public async Task SetSource(SongEntity songEntity)
		{

			if (!ItemsValueStateCheck(songEntity))
				return;

			await _cts.CancelAsync();
			_cts = new();

			try
			{
				_player.PropertyChanged -= PlayerStatusChanged;
				_player._player.Source = null;

				

				await _dispatcher.EnqueueAsync(() =>
					{
						SongEntity?.MediaButtonState = MediaButtonState.Idle;
						SongEntity = songEntity;
						SongEntity.MediaButtonState = MediaButtonState.Buffering;

					}).ConfigureAwait(true);


				string url = await songCaching.GetCache(songEntity.VideoId, _cts.Token);
				//string url = await AppPlayer.FetchSourceUrl(songEntity.VideoId, _cts.Token).ConfigureAwait(false);

				await Task.Delay(150);
			

				_player.SetUriSource(new(url));
				_player.PropertyChanged += PlayerStatusChanged;
				_player.Play();
				//_player.SetUriSource(new(url));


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

				_player.Toggle();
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
