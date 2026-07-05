using CommunityToolkit.Mvvm.ComponentModel;
using Spockify.Enums;
using Spockify.Extensions;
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

		public ObservableCollection<SongEntity> SongEntities { get; set; } = [];

		public ICollection<SongEntity> _SongEntities => SongEntities;

		public Playlist? _Playlist => SelectedPlaylist;

		public override void OnNavigatedTo(object? parameter)
			=> _ = FetchFullPlaylist((parameter as Playlist)!);

		private async Task FetchFullPlaylist(Playlist value)
		{
			_dispatcher.TryEnqueue(() =>
			{
				SelectedPlaylist = value;
			});

			var list = (await SongEntityService.SongEntitiesFromPlaylist(value))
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

