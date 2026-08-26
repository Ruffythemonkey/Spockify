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

		private Stream? _streamCache;
		private StreamMediaInput? _streamMedia;

		public event PropertyChangedEventHandler? PropertyChanged;

		public bool IsPlaying { get; set => SetProperty(ref field, value); }

		public TimeSpan Duration { get; set => SetProperty(ref field, value); }

		public TimeSpan Postion
		{
			get {
				if (Duration == TimeSpan.Zero)
				{
					return Duration;
				}
				return TimeSpan.FromTicks((long)(Duration.Ticks * _mediaPlayer.Position));
			}
		}

		public VLCState State { get; set => SetProperty(ref field, value); }

		public int Volume { get; set => SetProperty(ref field, value, () => _mediaPlayer?.Volume = value); }

		public AppPlayer()
		{
			_libvlc = new();
			_libvlc.SetUserAgent("Spockify", "Spockify");
			//_libvlc.Log += (_, e) => Debug.WriteLine(e.FormattedLog);
			_mediaPlayer = new(_libvlc);
			_mediaPlayer.Playing += _mediaPlayer_Playing;
			_mediaPlayer.LengthChanged += _mediaPlayer_LengthChanged;
			_mediaPlayer.PositionChanged += _mediaPlayer_PositionChanged;
			_mediaPlayer.VolumeChanged += _mediaPlayer_VolumeChanged;
		}

		private void _mediaPlayer_VolumeChanged(object? sender, MediaPlayerVolumeChangedEventArgs e)
		{
			if (e.Volume == -1) return;
			Volume = Convert.ToInt32(e.Volume * 100);
		}

		private void _mediaPlayer_PositionChanged(object? sender, MediaPlayerPositionChangedEventArgs e)
			=> App.MainWindow?.DispatcherQueue?.TryEnqueue(() => PropertyChanged?.Invoke(this, new(nameof(Postion))));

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

			//await media.Parse(MediaParseOptions.ParseNetwork);

			_mediaPlayer.Stop();
			_mediaPlayer.Media = null;
			Duration = TimeSpan.Zero;

			oldmedia?.Dispose();

			_mediaPlayer.Media = media;

			if (autoPlayMedia)
				_mediaPlayer.Play();
		}

		private void Media_StateChanged(object? sender, MediaStateChangedEventArgs e)
		{
			if (e.State == VLCState.Stopped)
			{
				App.MainWindow?.DispatcherQueue?.TryEnqueue(() =>
				{
					Duration = TimeSpan.Zero;
					PropertyChanged?.Invoke(this, new(nameof(Postion)));
				});
			}

			State = e.State;
		}

		public void SetMediaPostion(TimeSpan time)
		{
			_mediaPlayer.SeekTo(time);
		}

		public void TogglePlay() => _mediaPlayer.Pause();


		private void _mediaPlayer_Playing(object? sender, EventArgs e)
			=> IsPlaying = _mediaPlayer.IsPlaying;

		private void SetProperty<T>(ref T field, T value, Action? action = null, [CallerMemberName] string propName = "")
		{
			if (!Equals(field, value))
			{
				field = value;
				action?.Invoke();
				App.MainWindow?.DispatcherQueue.TryEnqueue(() =>
				PropertyChanged?.Invoke(this, new(propName)));
			}
		}

	}
}
