using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Windows.Media.Playback;

namespace Spockify.Models
{
	public class AppPlayer : INotifyPropertyChanged
	{
		public  MediaPlayer _player = new();

		public bool IsBuffering { get; set => SetProperty(ref field, value); }

		public MediaPlaybackState PlayerState { get; set => SetProperty(ref field, value); } = MediaPlaybackState.None;

		public TimeSpan Position { get; set => SetProperty(ref field, value); }

		public TimeSpan Duration { get; set => SetProperty(ref field, value); }

		public double Volume { get; set => SetProperty(ref field, value, () => _player.Volume = value); }

		public AppPlayer()
		{
			var _session = _player.PlaybackSession;
			_session.BufferingStarted += _session_BufferingStarted;
			_session.BufferingEnded += _session_BufferingEnded;
			_session.PlaybackStateChanged += _session_PlaybackStateChanged;
			_session.PositionChanged += _session_PositionChanged;
			_session.NaturalDurationChanged += _session_NaturalDurationChanged;
			Volume = _player.Volume;
			_player.RealTimePlayback = true;
		}

		public void SetUriSource(Uri uri) => _player.SetUriSource(uri);

		public void Play() => _player.Play();

		public void Pause() => _player.Pause();

		public void Toggle()
		{
			if (_player.CurrentState == MediaPlayerState.Playing)
			{
				Pause();
			}
			else { Play(); }
		}

		private void _session_NaturalDurationChanged(MediaPlaybackSession sender, object args)
			=> Duration = sender.NaturalDuration;

		private void _session_PositionChanged(MediaPlaybackSession sender, object args)
			=> Position = sender.Position;

		private void _session_PlaybackStateChanged(MediaPlaybackSession sender, object args)
			=> PlayerState = sender.PlaybackState;

		private void _session_BufferingEnded(MediaPlaybackSession sender, object args)
		=> IsBuffering = false;

		private void _session_BufferingStarted(MediaPlaybackSession sender, object args)
		=> IsBuffering = true;

		private void SetProperty<T>(ref T field, T value, Action? action = null, [CallerMemberName] string propName = "")
		{
			if (!EqualityComparer<T>.Default.Equals(field, value))
			{
				field = value;
				App.MainWindow?.DispatcherQueue?.TryEnqueue(() =>
				{
					PropertyChanged?.Invoke(this, new(propName));
					action?.Invoke();
				});
			}
		}

		public event PropertyChangedEventHandler? PropertyChanged;

		public Task WaitForPausedAsync()
		{
			var tcs = new TaskCompletionSource();

			void Handler(MediaPlaybackSession sender, object args)
			{
				if (sender.PlaybackState == MediaPlaybackState.Paused)
				{
					sender.PlaybackStateChanged -= Handler;
					tcs.SetResult();
				}
			}

			_player.PlaybackSession.PlaybackStateChanged += Handler;

			// Falls bereits pausiert
			if (_player.PlaybackSession.PlaybackState == MediaPlaybackState.Paused
			|| _player.PlaybackSession.PlaybackState == MediaPlaybackState.None)
			{
				_player.PlaybackSession.PlaybackStateChanged -= Handler;
				tcs.SetResult();
			}

			return tcs.Task;
		}
	}
}
