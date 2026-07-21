using CommunityToolkit.Mvvm.Input;
using Microsoft.UI.Xaml.Controls;
using Spockify.Helpers;
using Spockify.Interfaces;
using Spockify.Models.DBEntity;
using Spockify.Services;
using Spockify.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Spockify.Extensions
{
	public static class MenuFlyoutExtensions
	{

		private static AsyncRelayCommand<(Playlist playlist, SongEntity song)> AddPlaylistCommand
		= new AsyncRelayCommand<(Playlist playlist, SongEntity song)>(AddPlaylist);
		public static void CreatePlaylistItems(this MenuFlyout menuFlyout, SongEntity entity)
		{
			var menuPlaylist = menuFlyout.Items
			//find the First Item with name MenuPlaylist see in Templates
			.FirstOrDefault(x => (x.Tag is string s) && s == "MenuPlaylist");

			if (menuPlaylist is MenuFlyoutSubItem submenu)
			{

				submenu.Items.Clear();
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
					submenu.Items.Add(m);
				}

				submenu.IsEnabled = submenu.Items.Count > 0;

			}
		}

		private static async Task AddPlaylist((Playlist playlist, SongEntity song) data)
		{
			await App.GetService<PlaylistService>().AddSong(data.playlist, data.song);

			if (App.GetService<NavigationService>().FrameViewModel() is PlaylistViewModel viewModel
			&& Equals(data.playlist, viewModel.SelectedPlaylist))
			{
				await viewModel.FetchFullPlaylist(data.playlist);
			}
		}

		//private static int VirtualPlalistViewCalculation(SongEntity item, Playlist playlist, IEnumerable<SongEntity> viewList)
		//{ 

		//}
	}
}
