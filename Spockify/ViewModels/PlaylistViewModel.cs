using CommunityToolkit.Mvvm.ComponentModel;
using Spockify.Enums;
using Spockify.Extensions;
using Spockify.Helpers;
using Spockify.Interfaces;
using Spockify.Models.DBEntity;
using Spockify.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace Spockify.ViewModels
{
	public partial class PlaylistViewModel : BaseViewModel, ISongViewModel
	{

		[ObservableProperty]
		public partial Playlist SelectedPlaylist { get; set; } = null!;

		public ObservableListSongEntity SongEntities { get; } = [];

		public Playlist? _Playlist => SelectedPlaylist;

		public override void OnNavigatedTo(object? parameter)
		{
			if (parameter is Playlist playlist && !Equals(SelectedPlaylist, playlist))
			{
				_ = FetchFullPlaylist(playlist);
			}
		}



		public async Task FetchFullPlaylist(Playlist value)
		{
			_dispatcher.TryEnqueue(() =>
			{
				SelectedPlaylist = value;
			});

			var list = (await SongEntityService.SongEntitiesAsync(value))
							.SongOrder(value.SortDirection, value.Sorting);

			//Set the Status if Song Play
			App.GetService<PlayerControlViewModel>().SetSongMediaButtonStatus(list, StatusFindMode.ById);

			_dispatcher.TryEnqueue(() =>
			{
				SongEntities.ClearAndAddRange(list);
			});
		}

		public static bool CanReOrder(Enums.Sortings e)
			=> e == Enums.Sortings.User;

	}

}

