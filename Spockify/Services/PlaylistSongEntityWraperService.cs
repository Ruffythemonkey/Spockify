//using CommunityToolkit.Mvvm.ComponentModel;
//using Microsoft.UI.Dispatching;
//using Spockify.Extensions;
//using Spockify.Models.DBEntity;
//using Spockify.Views;
//using System;
//using System.Collections.Generic;
//using System.ComponentModel;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace Spockify.Services
//{
//	public partial class PlaylistSongEntityWraperService
//	(PlaylistService playlistService,
//	SongEntityService entityService,
//	NavigationService navigationService) : ObservableObject
//	{
//		[ObservableProperty]
//		public partial Playlist? SelectedPlaylist { get; private set; }

//		[ObservableProperty]
//		public partial bool CanReorderItems { get; set; }

//		private DispatcherQueue _dispatcher { get => App.MainWindow.DispatcherQueue; }

//		public PlaylistService PlaylistService => playlistService;
//		public SongEntityService EntityService => entityService;


//		#region PropertyChanges

//		partial void OnSelectedPlaylistChanged(Playlist? value)
//		{
//			if (value is Playlist playlist)
//			{
//				_ = LoadFromDatabaseFullPlaylist(playlist);
//			}
//		}

//		#endregion

//		#region WraperMethodes
//		public void SelectPlaylistAndNavigate(Playlist playlist)
//		{
//			SelectedPlaylist = playlist;
//			navigationService.Navigate<PlaylistPage>();
//		}

//		/// <summary>
//		/// Automations Methode when Call SelectPlaylistAndNavigate
//		/// </summary>
//		/// <param name="playlist"></param>
//		/// <returns></returns>
//		/// <exception cref="Exception"></exception>
//		private async Task LoadFromDatabaseFullPlaylist(Playlist playlist)
//		{
//			var p = await PlaylistService.FullPlaylistAsync(playlist);

//			var list = p?.SongEntities = p.SongEntities.SortPlaylist(playlist).ToList();
//			if (list is null)
//			{
//				throw new Exception("No Sequenz found");
//			}

//			await Task.Run(() =>
//			{
//				_dispatcher.TryEnqueue(() =>
//				{
//					EntityService.SongEntities.Clear();
//					foreach (var (item, index) in list.Select((item, index) => (item, index + 1)))
//					{
//						item.ItemIndex = index;
//						EntityService.SongEntities.Add(item);
//					}
//				});
//			});
//		}

//		#endregion

//	}
//}
