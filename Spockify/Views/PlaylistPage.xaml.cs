using Microsoft.UI.Xaml.Controls;
using Spockify.Enums;
using Spockify.Extensions;
using Spockify.Helpers;
using Spockify.Models.DBEntity;
using Spockify.ViewModels;
using System.Linq;
using System.Text.Json;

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

		private DragAndDropInstanceHelper DragHelper = App.GetService<DragAndDropInstanceHelper>();

		public PlaylistPage()
		{
			ViewModel = App.GetService<PlaylistViewModel>();
			InitializeComponent();
		}

		private void ListView_ItemClick(object sender, ItemClickEventArgs e)
		{
			
			if (e.ClickedItem is Enums.Sortings se)
			{
	
				Playlist pll = ViewModel.SelectedPlaylist;

				//TODO: hier muss noch mal drüber gefahren werden
				var sd = pll.SortDirection
				== SortDirection.Ascending ? SortDirection.Descending : SortDirection.Ascending;


				ViewModel.SongEntities.SongOrder(sd, se);

				//set data for Database
				pll.SortDirection = sd;
				pll.Sorting = se;
				
			}
		}

		private void ListView_DragItemsCompleted(ListViewBase sender, DragItemsCompletedEventArgs args)
		{
			DragHelper.ReOrderItems = true;
			if (args.DropResult == Windows.ApplicationModel.DataTransfer.DataPackageOperation.Move)
			{
				ViewModel.SongEntities.SetOnReorderItems(ViewModel.SelectedPlaylist.SortDirection);
				
				//Reorder Cannont dected by 
				ViewModel.SongListManager.ExchangeView();
				_ = ViewModel.SongEntityService.UpdateSortOrder(ViewModel.SongEntities);
			}
		}

		private void MainListView_DragItemsStarting(object sender, DragItemsStartingEventArgs e)
		{
			DragHelper.ReOrderItems = false;
			if (e.Items.First() is SongEntity song)
			{
				var j = JsonSerializer.Serialize(song);
				e.Data.SetText(j);
			}
		}
	}
}
