using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Spockify.Models.DBEntity;
using Spockify.Services;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;
using Spockify.Extensions;
using Microsoft.Web.WebView2.Core;

namespace Spockify.ViewModels
{
	public partial class PlaylistViewModel() : BaseViewModel
	{
		[ObservableProperty]
		public partial Playlist SelectedPlaylist { get; set; }

		public override void OnNavigatedTo(object? parameter)
			=> _ = FetchFullPlaylist((parameter as Playlist)!);

		private async Task FetchFullPlaylist(Playlist value)
		{
			_dispatcher.TryEnqueue(() => SelectedPlaylist = value);
			await SongEntityService.SongEntitiesFromPlaylist(value);
		}

		public static bool CanReOrder(Playlist? playlist)
			=> playlist?.Sorting == Enums.SortingEnum.User;

		[RelayCommand]
		private async Task Sort()
		{
			if (SelectedPlaylist is null) return;
			_dispatcher.TryEnqueue(() =>
			{
				 SongEntityService.SongEntities.SortPlaylist(SelectedPlaylist);
				foreach (var (item, index) in SongEntityService.SongEntities.Select((item, index) => (item, index)))
				{
					item.ItemIndex = index;
					item.PropChange(nameof(item.ItemIndex));
				}
			});
			await PlaylistService.UpdatePlaylistAsync(SelectedPlaylist);
		}
	}

}

