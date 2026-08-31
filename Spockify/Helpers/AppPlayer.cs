using LibVLCSharp.Shared;
using Spockify.Extensions;
using System;
using System.ComponentModel;
using System.Diagnostics;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

namespace Spockify.Helpers
{
	public class AppPlayer : INotifyPropertyChanged
	{

		public readonly LibVLC _libvlc;

		public readonly MediaPlayer _mediaPlayer;

		private bool _isUpdatingVolumeFromPlayer;

		private Stream? _streamCache;

		private StreamMediaInput? _streamMedia;

		public event PropertyChangedEventHandler? PropertyChanged;

		public bool IsPlaying { get => _mediaPlayer.IsPlaying; }

		public TimeSpan Duration { get; set => SetProperty(ref field, value); }

		public TimeSpan Postion
		{
			get => Duration == TimeSpan.Zero
				 ? Duration
				 : TimeSpan.FromTicks((long)(Duration.Ticks * _mediaPlayer.Position));
		}

		public VLCState State { get => _mediaPlayer.Media?.State ?? VLCState.NothingSpecial; }

		public int Volume
		{
			get;
			set => SetProperty(ref field, value, () =>
			{
				if (!_isUpdatingVolumeFromPlayer)
				{
					_mediaPlayer?.Volume = value;
				}
			});
		}

		public AppPlayer()
		{
			_libvlc = new();
			_libvlc.SetUserAgent("Spockify", "Spockify");
			//_libvlc.Log += (_, e) => Debug.WriteLine(e.FormattedLog);
			_mediaPlayer = new(_libvlc);
			_mediaPlayer.LengthChanged += _mediaPlayer_LengthChanged;
			_mediaPlayer.PositionChanged += _mediaPlayer_PositionChanged;
			_mediaPlayer.VolumeChanged += _mediaPlayer_VolumeChanged;
		}

		private void _mediaPlayer_VolumeChanged(object? sender, MediaPlayerVolumeChangedEventArgs e)
		{
			if (e.Volume == -1) return;

			_isUpdatingVolumeFromPlayer = true;
			try
			{
				Volume = Convert.ToInt32(e.Volume * 100);
			}
			finally
			{
				_isUpdatingVolumeFromPlayer = false;
			}
		}

		private void _mediaPlayer_PositionChanged(object? sender, MediaPlayerPositionChangedEventArgs e)
			=> EnqueuePropChanged(nameof(Postion));

		private void _mediaPlayer_LengthChanged(object? sender, MediaPlayerLengthChangedEventArgs e)
		 => Duration = TimeSpan.FromMilliseconds(e.Length);

		public async Task SetSource(string url, bool autoPlayMedia = true)
		{
			var oldmedia = _mediaPlayer.Media;
			oldmedia?.StateChanged -= Media_StateChanged;


			Media media = new(_libvlc, new Uri(url));
			media.StateChanged += Media_StateChanged;

			//await media.Parse(MediaParseOptions.ParseNetwork);

			_mediaPlayer.Stop();
			_mediaPlayer.Media = null;
			Duration = TimeSpan.Zero;

			oldmedia?.Dispose();
			_mediaPlayer.Media = media;

			if (autoPlayMedia)
				_mediaPlayer.Play();
		}

		public async Task SetSourceStream(Stream stream, bool autoPlayMedia = true)
		{
			var oldmedia = _mediaPlayer.Media;
			oldmedia?.StateChanged -= Media_StateChanged;

			_streamCache?.Dispose();
			_streamCache = stream;
			_streamMedia?.Dispose();
			_streamMedia = new StreamMediaInput(_streamCache);

			Media media = new(_libvlc, _streamMedia, ":no-video");
			media.StateChanged += Media_StateChanged;

			_mediaPlayer.Media = null;
			Duration = TimeSpan.Zero;

			oldmedia?.Dispose();

			_mediaPlayer.Media = media;

			if (autoPlayMedia)
				_mediaPlayer.Play();
		}

		private VLCState currentState = VLCState.NothingSpecial;
		private void Media_StateChanged(object? sender, MediaStateChangedEventArgs e)
		{
			if (e.State == VLCState.NothingSpecial || e.State == currentState) return;

			currentState = e.State;

			if (e.State == VLCState.Stopped)
			{
				Duration = TimeSpan.Zero;
				EnqueuePropChanged(nameof(Postion));
			}
			EnqueuePropChanged(nameof(State));
			EnqueuePropChanged(nameof(IsPlaying));
		}

		public void SetMediaPostion(TimeSpan time)
		{
			_mediaPlayer.SeekTo(time);
		}

		public void TogglePlay() => _mediaPlayer.Pause();

		private void EnqueuePropChanged(string name)
		{
			App.MainWindow.DispatcherQueue.TryEnqueue(()
					=> PropertyChanged?.Invoke(this, new(name)));
		}

		private void SetProperty<T>(ref T field, T value, Action? action = null, [CallerMemberName] string propName = "")
		{
			if (!Equals(field, value))
			{
				field = value;
				action?.Invoke();
				EnqueuePropChanged(propName);
			}
		}

	}
}
