using CommunityToolkit.Mvvm.ComponentModel;
using Spockify.Models.DBEntity;
using Spockify.Services;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace Spockify.ViewModels
{
	public partial class PlaylistViewModel(PlaylistService playlistService) : BaseViewModel
	{
		[ObservableProperty]
		public partial Playlist SelectedPlaylist { get; set; }

		public override void OnNavigatedTo(object? parameter)
			=> _ = FetchFullPlaylist((parameter as Playlist)!);

		private async Task FetchFullPlaylist(Playlist value)
		{
			_dispatcher.TryEnqueue(() => SelectedPlaylist = value);
			if (await playlistService.FullPlaylistAsync(value) is Playlist playlist)
			{
				_dispatcher.TryEnqueue(() =>
				{
					SelectedPlaylist = playlist;
					SongEntityService.SongEntities.Clear();
					foreach (var item in playlist.SongEntities)
					{
						SongEntityService.SongEntities.Add(item);
						//SongEntities.Add(item,()=>{ item.SortOrder = SongEntities.Count; });
					}
				});
			}
		}
	}

}

