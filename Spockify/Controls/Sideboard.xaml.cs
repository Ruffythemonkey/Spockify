using CommunityToolkit.Mvvm.Input;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Spockify.ContentDialogs;
using Spockify.Helpers;
using Spockify.Interfaces;
using Spockify.Models;
using Spockify.Models.DBEntity;
using Spockify.Services;
using Spockify.Views;
using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using Windows.ApplicationModel.DataTransfer;
using Spockify.Extensions;
using Windows.Graphics.Printing.PrintSupport;
using CommunityToolkit.WinUI;
using Spockify.ViewModels;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Spockify.Controls;



public sealed partial class Sideboard : UserControl
{
	public ObservableCollection<Playlist> Playlists { get => PlaylistService.Playlists; }
	private PlaylistService PlaylistService { get => App.GetService<PlaylistService>(); }

	private SongListManagerService SongListManager { get => App.GetService<SongListManagerService>(); }

	private readonly NavigationService _navi = App.GetService<NavigationService>();
	private DragAndDropInstanceHelper DragAndDropHelper { get => App.GetService<DragAndDropInstanceHelper>(); }

	public Sideboard()
	{
		InitializeComponent();
	}

	private async void btn_createPlaylist_Click(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
	{
		CreatePlaylistContentControl dialog = new();
		await dialog.ContentDialog.ShowAsync();
	}


	#region RelayCommands

	[RelayCommand]
	private async Task Remove(Playlist e)
	{
		if (_navi.FrameViewModel() is ISongViewModel songView && Equals(songView._Playlist, e))
		{
			_navi.Navigate<MainPage>();
		}
		await PlaylistService.DeleteAsync(e);
	}

	[RelayCommand]
	private async Task Edit(Playlist e)
	{
		EditPlaylistContentControl dialog = new(e);
		await dialog.ContentDialog.ShowAsync();
	}

	[RelayCommand]
	private async Task Test(object? e)
	{

		await Task.CompletedTask;
	}

	[RelayCommand]
	private void Navigate(Playlist e)
		=> _navi.Navigate<PlaylistPage>(e);
	#endregion

	private void ListView_DragItemsCompleted(ListViewBase sender, DragItemsCompletedEventArgs args)
	{
		if (args.DropResult == DataPackageOperation.Move)
		{
			SetListViewItemAllowDrop(true);
			_ = PlaylistService.SortAsync();
		}
	}

	private bool _compactMode;
	private void MainGrid_SizeChanged(object sender, Microsoft.UI.Xaml.SizeChangedEventArgs e)
	{

		LibraryTextBlock.Visibility = e.NewSize.Width <= 165
		? Microsoft.UI.Xaml.Visibility.Collapsed : Microsoft.UI.Xaml.Visibility.Visible;

		if (!_compactMode && e.NewSize.Width <= 160)
		{
			SideListView.ItemTemplate = ListViewCompact;
			_compactMode = true;
		}
		else if (_compactMode && e.NewSize.Width > 160)
		{
			SideListView.ItemTemplate = ListViewFull;
			_compactMode = false;
		}
	}

	private void ListView_ItemClick(object sender, ItemClickEventArgs e)
	{
		_navi.Navigate<PlaylistPage>(e.ClickedItem);
	}

	private void ListViewItem_Drop(object sender, DragEventArgs e)
	{
		if (sender is FrameworkElement element && element.DataContext is Playlist playlist)
		{
			_ = AddToDataBaseAsync(e, playlist);
		}
	}

	private async Task AddToDataBaseAsync(DragEventArgs e, Playlist playlist)
	{
		var str = await e.DataView.GetTextAsync();
		if (JsonSerializer.Deserialize<SongEntity>(str) is SongEntity request)
		{
			await InfoServiceCopyExtension.CopyTo(request, playlist);
		}
	}

	private void ListViewItem_DragEnter(object sender, DragEventArgs e)
	{
		if (sender is FrameworkElement element && element.DataContext is Playlist playlist)
		{
			e.DragUIOverride.Caption = playlist.Name;
		}
		e.AcceptedOperation = DataPackageOperation.Link;
	}

	private void SideListView_DragItemsStarting(object sender, DragItemsStartingEventArgs e)
	{
		SetListViewItemAllowDrop(false);
	}

	private void SetListViewItemAllowDrop(bool v)
	{
		foreach (var item in SideListView.Items)
		{
			if (SideListView.ContainerFromItem(item) is ListViewItem lvi)
			{
				lvi.AllowDrop = v;
			}
		}
	}


	private void PlayButton_Click(object sender, RoutedEventArgs e)
	{
		SongListManager.PlaylistButtonExchange((((FrameworkElement)sender).DataContext as Playlist));
	}

	private void FullListViewItem_PointerEntered(object sender, Microsoft.UI.Xaml.Input.PointerRoutedEventArgs e)
	{
		var element = ((FrameworkElement)sender);
		var playlist = element.DataContext as Playlist;
		var btn = element.FindDescendant("PlayButton");

		if (playlist.HasItems)
		{
			btn.Opacity = 1;
		}

	}

	private void FullListViewItem_PointerExited(object sender, Microsoft.UI.Xaml.Input.PointerRoutedEventArgs e)
	{
		var element = ((FrameworkElement)sender);
		var btn = element.FindDescendant("PlayButton");
		btn.Opacity = 0;
	}
}
