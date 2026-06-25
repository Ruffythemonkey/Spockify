using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using dlpprovider.Args;
using dlpprovider.Extensions;
using Spockify.Controls.MediaButton;
using Spockify.Models;
using Spockify.Models.DBEntity;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Windows.Media.Core;
using Windows.Media.Playback;

namespace Spockify.ViewModels
{
	public partial class PlayerControlViewModel : BaseViewModel
	{

		public AppPlayer _player = new();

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
		private void PlayPause()
		{
			if (_player.PlayerState == MediaPlaybackState.Playing)
			{
				_player.Pause();
			}
			else
			{
				_player.Play();
			}
		}

		public async Task SetSource(SongEntity songEntity)
		{
			if ( SongEntity?.Equals(songEntity) ?? false)
			{
				if (SongEntity.MediaButtonState == MediaButtonState.Buffering)
				{
					return;
				}
				if (SongEntity.MediaButtonState == MediaButtonState.Playing)
				{
					_player.Pause();	
				}else
				{
					_player.Play();
				}
				return;
			}
			_player._player.Source = null;
			SongEntity?.MediaButtonState = MediaButtonState.Idle;
			songEntity.MediaButtonState = MediaButtonState.Buffering;	
			SongEntity = songEntity;
			
			_player.PropertyChanged -= PlayerStatusChanged;		
			_player.Pause();
					
			await FetchUrl(songEntity);
			_player.SetUriSource(new(songEntity.MetaUrl));

			_player.PropertyChanged += PlayerStatusChanged;
			
			_player.Play();
		}

		public static string SourceString(SongEntity entity) => $"https://music.youtube.com/watch?v={entity.VideoId}";

		private async Task FetchUrl(SongEntity entity)
		{
			try
			{

				var lnk = SourceString(entity);
				DlpArgs args = new DlpArgs().BestAudio().GetUrl().NoWarnings().UseNodeJs().QuiteMode().DownloadUrl(lnk);

				var d = DateTime.Now;

				var str = await dlpprovider.DlpProvider.Console(args);

				var x = DateTime.Now - d;
				Debug.WriteLine(x.ToString());

				entity.MetaUrl = str;
			}
			catch (Exception)
			{

				throw;
			}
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
