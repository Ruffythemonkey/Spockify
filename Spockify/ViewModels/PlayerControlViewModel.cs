using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using dlpprovider.Args;
using dlpprovider.Extensions;
using Spockify.Models.DBEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Windows.Media.Core;
using Windows.Media.Playback;

namespace Spockify.ViewModels
{
	public partial class PlayerControlViewModel : BaseViewModel
	{

		//public PlayerControlViewModel()
		//{
		//	MediaPlayer.Source = MediaSource.CreateFromUri(new Uri("https://rr6---sn-8vq54voxqx-cxgs.googlevideo.com/videoplayback?expire=1781801439&ei=f80zavG3Aryni9oPhfPheQ&ip=2a00%3A10%3A3f6c%3Ae001%3Ab42d%3A23%3Ace25%3A1c01&id=o-AEUnKlta0ooIlZUA3ux-5619UFjkpOAF5dH2IP6BBY3F&itag=251&source=youtube&requiressl=yes&xpc=EgVo2aDSNQ%3D%3D&cps=387&met=1781779839%2C&mh=KF&mm=31%2C29&mn=sn-8vq54voxqx-cxgs%2Csn-u1i5h5-5q&ms=au%2Crdu&mv=m&mvi=6&pl=41&rms=au%2Cau&gcr=de&initcwndbps=2057500&bui=ARmQxEXcmeuqxG1kodYlTqrSQe-kSGNUIYfW5Ji-wrB68G8yAUsCj4J_YZ2x_zdugySAAotftZgFgA4D&spc=SQ-umiSTZJNrImrIPOGKMOTSE8Nrr0dqzvGBt-A1mYpN&vprv=1&svpuc=1&mime=audio%2Fwebm&rqh=1&gir=yes&clen=3868918&dur=246.781&lmt=1759841690383119&mt=1781779304&fvip=1&keepalive=yes&fexp=51565116%2C51565682%2C51987687&c=ANDROID_VR&txp=1432534&sparams=expire%2Cei%2Cip%2Cid%2Citag%2Csource%2Crequiressl%2Cxpc%2Cgcr%2Cbui%2Cspc%2Cvprv%2Csvpuc%2Cmime%2Crqh%2Cgir%2Cclen%2Cdur%2Clmt&sig=AHEqNM4wRgIhAJ4oaf8LaGeARVElzNk82pgqEhJmD6KZryf28GoCzcpkAiEAjT83zUcW-wvd_5hBWXEoQQMv8t83UCSRnBL-oO8vRBk%3D&lsparams=cps%2Cmet%2Cmh%2Cmm%2Cmn%2Cms%2Cmv%2Cmvi%2Cpl%2Crms%2Cinitcwndbps&lsig=APaTxxMwRQIgRrUDpXga8hToNS1fFNmjNhiYXxvLsuD_BjOdaFrHM0gCIQCvBlCxM9ED39efayE5ZXo0sRT6Q2un2_kH2Fy96q-_tw%3D%3D"));
		//	MediaPlayer.Volume = 0.5;
		//	MediaPlayer.Play();
		//	//MediaPlayer.AudioDeviceType.
		//}



		public MediaPlayer _mediaPlayer { get; set; } = new();

		public double SongMaxSeconds { get => _mediaPlayer.NaturalDuration.TotalSeconds; }

		[ObservableProperty]
		public partial int Volume { get; set; }

		[ObservableProperty]
		public partial Playlist Playlist { get; set; } = null!;

		[ObservableProperty]
		public partial SongEntity SongEntity { get; set; } = null!;

		[RelayCommand]
		private void Play() => _mediaPlayer.Play();

		[RelayCommand]
		private void Pause() => _mediaPlayer.Pause();

	
		public void SetSource(Playlist playlist)
		{
			Playlist = playlist;

		}

		public async Task SetSource(SongEntity songEntity)
		{
			await FetchUrl(songEntity);
			_dispatcher.TryEnqueue(() =>
			{
				_mediaPlayer.Source = 
				MediaSource
				.CreateFromUri
				(new Uri(songEntity.MetaUrl));
				_mediaPlayer.Play();
			});
		}

		public static string SourceString(SongEntity entity) => $"https://music.youtube.com/watch?v={entity.VideoId}";

		private async Task FetchUrl(SongEntity entity)
		{
			try
			{
				
				var lnk = SourceString(entity);
				DlpArgs args = new DlpArgs().BestAudio().GetUrl().NoWarnings().UseNodeJs().QuiteMode().DownloadUrl(lnk);

				var str = await dlpprovider.DlpProvider.Console(args);
				entity.MetaUrl = str;
			}
			catch (Exception)
			{

				throw;
			}
		}

	}
}
