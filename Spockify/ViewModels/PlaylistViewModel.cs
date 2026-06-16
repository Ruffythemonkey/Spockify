using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.WinUI.Collections;
using Spockify.Extensions;
using Spockify.Models.DBEntity;
using Spockify.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

namespace Spockify.ViewModels
{
	public partial class PlaylistViewModel : BaseViewModel
	{

		[ObservableProperty]
		public partial Playlist SelecetedPlaylist { get; set; } = null!;

		public ObservableCollection<SongEntity> SongEntities { get; set; } = [];

		public override void OnNavigatedTo(object? parameter)
			=> _ = FetchFullPlaylist((parameter as Playlist)!);

		private async Task FetchFullPlaylist(Playlist value)
		{
			_dispatcher.TryEnqueue(() =>
			{
				SelecetedPlaylist = value;
			});

			var list = (await SongEntityService.SongEntitiesFromPlaylist(value))
							.SongOrder(value.SortDirection, value.Sorting);

			_dispatcher.TryEnqueue(() =>
			{
				SongEntities.ClearAndAddRange(list);
			});
		}

		public static bool CanReOrder(Enums.SortingEnum e)
			=> e == Enums.SortingEnum.User;

	}

}

