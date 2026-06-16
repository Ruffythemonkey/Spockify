using CommunityToolkit.WinUI.Collections;
using Microsoft.UI.Xaml.Controls;
using Spockify.Extensions;
using Spockify.Models.DBEntity;
using Spockify.ViewModels;
using System.Collections.Generic;
using System.Linq;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Spockify.Views
{
	/// <summary>
	/// An empty page that can be used on its own or navigated to within a Frame.
	/// </summary>
	public sealed partial class PlaylistPage : Page
	{
		public PlaylistViewModel ViewModel { get; }
		public PlaylistPage()
		{
			ViewModel = App.GetService<PlaylistViewModel>();
			InitializeComponent();
		}

		private void ListView_ItemClick(object sender, ItemClickEventArgs e)
		{
			if (e.ClickedItem is Enums.SortingEnum se)
			{
				var pll = ViewModel.SelecetedPlaylist;

				var sd = pll.SortDirection
				== SortDirection.Ascending ? SortDirection.Descending : SortDirection.Ascending;

				ViewModel.SongEntities.SongOrder(sd, se);
				
				//set data for Database
				pll.SortDirection = sd;
				pll.Sorting = se;
				//prop Change for Ui Arrows
				pll.PropChange(nameof(pll.SortDirection));
				//update Database
				_ = ViewModel.PlaylistService.UpdateSortOrder(pll);
			}
		}

		private void ListView_DragItemsCompleted(ListViewBase sender, DragItemsCompletedEventArgs args)
		{
			if (args.DropResult == Windows.ApplicationModel.DataTransfer.DataPackageOperation.Move)
			{
				ViewModel.SongEntities.SetOnReorderItems(ViewModel.SelecetedPlaylist.SortDirection);
			}
		}


	}
}
