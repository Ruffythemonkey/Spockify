using CommunityToolkit.Mvvm.ComponentModel;
using Spockify.Models.DBEntity;
using Spockify.Services;
using System;
using System.Threading.Tasks;

namespace Spockify.ViewModels
{
	public partial class PlaylistViewModel(PlaylistService playlistService) : BaseViewModel
	{
		[ObservableProperty]
		public partial Playlist SelectedPlaylist { get; set; }

		public override void OnNavigatedTo(object? parameter)
			=> SelectedPlaylist = (parameter as Playlist)!;

		partial void OnSelectedPlaylistChanged(Playlist value)
		{
			_ = FetchFullPlaylist(value);
		}

		private async Task FetchFullPlaylist(Playlist value)
		{
			if (await playlistService.FullPlaylist(value) is Playlist playlist)
			{
				_dispatcher.TryEnqueue(() => SelectedPlaylist = playlist);
			}
		}
	}

}

