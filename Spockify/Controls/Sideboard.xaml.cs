using CommunityToolkit.Mvvm.Input;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Spockify.ContentDialogs;
using Spockify.Helpers;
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
using Windows.Graphics.Printing.PrintSupport;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Spockify.Controls;



public sealed partial class Sideboard : UserControl
{
	public ObservableCollection<Playlist> Playlists { get => PlaylistService.Playlists; }
	private PlaylistService PlaylistService { get => App.GetService<PlaylistService>(); }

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

	[RelayCommand]
	private async Task Remove(Playlist e)
	=> await PlaylistService.DeleteAsync(e);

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

	private void ListView_DragItemsCompleted(ListViewBase sender, DragItemsCompletedEventArgs args)
	{
		if (args.DropResult == Windows.ApplicationModel.DataTransfer.DataPackageOperation.Move)
		{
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
		if (sender is FrameworkElement element && element.DataContext is Playlist playlists)
		{
			_ = AddToDataBaseAsync(e, playlists);
		}
	}

	private async Task AddToDataBaseAsync(DragEventArgs e, Playlist playlists)
	{
		var str = await e.DataView.GetTextAsync();
		if (JsonSerializer.Deserialize<YTMusicRequest>(str) is YTMusicRequest request)
		{
			//playlists.SongEntities.Add(new() { YTMusicRequest = request });
			//await PlaylistService.UpdatePlaylistAsync(playlists);
			//await PlaylistService.AddSongAsync(playlists, new() { YTMusicRequest = request});
			await PlaylistService.AddSong(playlists, new(request));
		}
	}

	private void ListViewItem_DragEnter(object sender, DragEventArgs e)
	{
		e.AcceptedOperation = Windows.ApplicationModel.DataTransfer.DataPackageOperation.Link;

	}
}
