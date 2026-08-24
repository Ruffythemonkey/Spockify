using CommunityToolkit.WinUI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using Spockify.Helpers;
using Spockify.Models.DBEntity;
using Spockify.ViewModels;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Text.Json;
using System.Threading.Tasks;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Spockify.Views
{
	/// <summary>
	/// An empty page that can be used on its own or navigated to within a Frame.
	/// </summary>
	public sealed partial class SearchPage : Page
	{
		public SearchViewModel ViewModel { get; }
		private DragAndDropInstanceHelper DragAndDropHelper { get => App.GetService<DragAndDropInstanceHelper>(); }

		public SearchPage()
		{
			ViewModel = App.GetService<SearchViewModel>();
			InitializeComponent();
		}

		private bool _isLazyLoading;
		private async void SearchPage_ViewChanged(object? sender, ScrollViewerViewChangedEventArgs e)
		{
			if (_isLazyLoading || ViewModel.SongEntities.Count == 0) return;

			if (sender is ScrollViewer sv && sv.VerticalOffset >= sv.ScrollableHeight - 300)
			{
				_isLazyLoading = true;
				await ViewModel.LazyLoadDataAsync();
				_isLazyLoading = false;
			}
		}

		private void ListView_DragItemsStarting(object sender, DragItemsStartingEventArgs e)
		{
			if (e.Items[0] is SongEntity song)
			{
				DragAndDropHelper.ReOrderItems = false;
				var str = JsonSerializer.Serialize(song);
				e.Data.SetText(str);
			}
		}

		private void ListView_DragItemsCompleted(ListViewBase sender, DragItemsCompletedEventArgs args)
		{
			DragAndDropHelper.ReOrderItems = true;
		}

		private void ListViewSearch_Loaded(object sender, RoutedEventArgs e)
		{
			ListViewSearch.FindDescendant<ScrollViewer>()?.ViewChanged += SearchPage_ViewChanged;
		}

	}
}
