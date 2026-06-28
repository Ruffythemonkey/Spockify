using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.WinUI;
using LibVLCSharp.Shared;
using Spockify.Controls.MediaButton;
using Spockify.Enums;
using Spockify.Extensions;
using Spockify.Helpers;
using Spockify.Models.DBEntity;
using Spockify.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Linq.Expressions;
using System.Threading;
using System.Threading.Tasks;

namespace Spockify.ViewModels
{
	public partial class PlayerControlViewModel(SongCachingService songCaching) : BaseViewModel
	{

		public readonly AppPlayer _player = new();

		private CancellationTokenSource _cts = new();

		private void PlayerStatusChanged(object? sender, PropertyChangedEventArgs e)
		{
			if (e.PropertyName == nameof(AppPlayer.State))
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
				_player.Stop();



				await _dispatcher.EnqueueAsync(() =>
				{
					SongEntity?.MediaButtonState = MediaButtonState.Idle;
					SongEntity = songEntity;
					SongEntity.MediaButtonState = MediaButtonState.Buffering;

				});


				var url = await songCaching.GetCache(songEntity.VideoId, _cts.Token);
		
				
				//var url = await AppPlayerExtensions.FetchSourceUrl(songEntity.VideoId, _cts.Token);
				await _player.SetSource(url);
				_player.PropertyChanged += PlayerStatusChanged;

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
