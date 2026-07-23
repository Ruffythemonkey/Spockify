using CommunityToolkit.Mvvm.Input;
using Microsoft.UI.Xaml.Controls;
using Spockify.Models.DBEntity;
using Spockify.Services;
using Spockify.ViewModels;
using System.Threading.Tasks;

namespace Spockify.Extensions
{
	public static class MenuFlyoutExtensions
	{

		private static AsyncRelayCommand<(Playlist playlist, SongEntity song)> AddPlaylistCommand
		= new AsyncRelayCommand<(Playlist playlist, SongEntity song)>(AddPlaylist);
		public static void CreatePlaylistItems(this MenuFlyoutSubItem subMenu, SongEntity entity)
		{
			var playlists = App.GetService<PlaylistService>().Playlists;

			foreach (var item in playlists)
			{
				if (item.Id == entity.PlaylistId)
				{
					continue;
				}

				var m = new MenuFlyoutItem()
				{
					Text = item.Name,
					Command = AddPlaylistCommand,
					CommandParameter = (item, entity)
				};
				subMenu.Items.Add(m);
			}

			subMenu.IsEnabled = subMenu.Items.Count > 0;

		}

		private static async Task AddPlaylist((Playlist playlist, SongEntity song) data)
		{
			await App.GetService<PlaylistService>().AddSong(data.playlist, data.song);
			App.AppInfo.CopyToInfoMessage(data.song.Title, data.playlist.Name);

			if (App.GetService<NavigationService>().FrameViewModel() is PlaylistViewModel viewModel
			&& Equals(data.playlist, viewModel.SelectedPlaylist))
			{
				await viewModel.FetchFullPlaylist(data.playlist);
			}
		}
	}
}
