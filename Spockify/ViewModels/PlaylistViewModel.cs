using CommunityToolkit.Mvvm.ComponentModel;
using Spockify.Extensions;
using Spockify.Models;
using Spockify.Models.DBEntity;
using Spockify.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace Spockify.ViewModels
{
	public partial class PlaylistViewModel(PlaylistService playlistService) : BaseViewModel
	{
		[ObservableProperty]
		public partial Playlist SelectedPlaylist { get; set; }

		public ObservableCollection<YTMusicRequest> YTMusics { get; set; } = [];

		public override void OnNavigatedTo(object? parameter)
			=> _ = FetchFullPlaylist((parameter as Playlist)!);


		private async Task FetchFullPlaylist(Playlist value)
		{
			_dispatcher.TryEnqueue(() => SelectedPlaylist = value);
			if (await playlistService.FullPlaylist(value) is Playlist playlist)
			{
				_dispatcher.TryEnqueue(() =>
				{
					SelectedPlaylist = playlist;
					YTMusics.Clear();
					foreach (var item in playlist.GetYTMusicRequests())
					{
						YTMusics.Add(item);
					}
				});
			}
		}
	}

}

