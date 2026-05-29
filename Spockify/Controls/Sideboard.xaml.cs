using CommunityToolkit.Mvvm.Input;
using Microsoft.UI.Xaml.Controls;
using Spockify.ContentDialogs;
using System;
using System.Threading.Tasks;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Spockify.Controls;

public sealed partial class Sideboard : UserControl
{
	public Sideboard()
	{
		InitializeComponent();
	}

	private async void btn_createPlaylist_Click(object sender, Microsoft.UI.Xaml.RoutedEventArgs e)
	{
		CreatePlaylistContentControl dialog = new();
		await dialog.ContentDialog.ShowAsync();
	}
}
