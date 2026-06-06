using CommunityToolkit.Mvvm.Input;
using Microsoft.UI.Xaml.Controls;
using Spockify.ContentDialogs;
using Spockify.Models.DBEntity;
using Spockify.Services;
using System;
using System.Collections.ObjectModel;
using System.Threading.Tasks;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Spockify.Controls;

public sealed partial class Sideboard : UserControl
{
	public ObservableCollection<Playlist> Playlists { get => PlaylistService.Playlists; }
	private PlaylistService PlaylistService { get => App.GetService<PlaylistService>(); }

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

}
