using LibVLCSharp.Shared;
using System;
using System.ComponentModel;
using System.IO;
using System.Runtime.CompilerServices;
using System.Threading;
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

		public TimeSpan LoadingPosition { get; set => SetProperty(ref field, value); }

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

		private bool _volumePanding;

		public int SourceVolume;

		public AppPlayer()
		{
			_libvlc = new();
			_libvlc.SetUserAgent(AppPaths.UserAgent, AppPaths.UserAgent);
			//_libvlc.Log += (_, e) => Debug.WriteLine(e.FormattedLog);
			_mediaPlayer = new(_libvlc);
			_mediaPlayer.LengthChanged += _mediaPlayer_LengthChanged;
			_mediaPlayer.PositionChanged += _mediaPlayer_PositionChanged;
			_mediaPlayer.VolumeChanged += _mediaPlayer_VolumeChanged;
			_mediaPlayer.MediaChanged += _mediaPlayer_MediaChanged;

		}

		private void _mediaPlayer_MediaChanged(object? sender, MediaPlayerMediaChangedEventArgs e)
		{
			e.Media.StateChanged += Media_StateChanged;
		}

		private void _mediaPlayer_VolumeChanged(object? sender, MediaPlayerVolumeChangedEventArgs e)
		{
			if (e.Volume == -1 || _volumePanding) return;

			ThreadPool.QueueUserWorkItem(_ =>
			{
				_isUpdatingVolumeFromPlayer = true;
				try
				{
					Volume = Convert.ToInt32(e.Volume * 100);
				}
				finally
				{
					_isUpdatingVolumeFromPlayer = false;
				}
			});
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

		public async Task ReleaseResources()
		{
			var media = _mediaPlayer.Media;
			if (media != null)
				media.StateChanged -= Media_StateChanged;

			await Task.Run(() => _mediaPlayer.Stop());
			EnqueuePropChanged(nameof(State));
			//_mediaPlayer.TimeChanged += _mediaPlayer_TimeChanged;

			_mediaPlayer.Media = null;


			_streamMedia?.Dispose();
			_streamCache?.Dispose();
			_streamMedia = null;
			_streamCache = null;

			media?.Dispose();
		}

		public async Task SetSourceStream(Stream stream)
		{
			_streamCache = stream;
			_streamMedia = new StreamMediaInput(_streamCache);

			Media media = new(_libvlc, _streamMedia, ":no-video");
			_mediaPlayer.Play(media);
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
				_volumePanding = true;
			}

			//fix Volume Change
			if (e.State == VLCState.Playing && _volumePanding)
			{
				ThreadPool.QueueUserWorkItem(async _ =>
				{
					await Task.Delay(200);
					_mediaPlayer.Volume = Volume;
					_volumePanding = false;
				});
			}

			//Start Postion for auto loading
			if (e.State == VLCState.Playing && LoadingPosition != TimeSpan.Zero)
			{
				App.MainWindow.DispatcherQueue.TryEnqueue(() =>
				{
					SetMediaPostion(LoadingPosition);
					_mediaPlayer.Pause();
					LoadingPosition = TimeSpan.Zero;
				});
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
