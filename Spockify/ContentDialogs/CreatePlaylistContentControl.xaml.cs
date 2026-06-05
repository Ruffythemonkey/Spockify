using System;
using System.IO;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using System.ComponentModel;
using Microsoft.Windows.Storage.Pickers;
using CommunityToolkit.WinUI;
using System.Linq;
using Spockify.Services;
// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Spockify.ContentDialogs;

/// <summary>
/// An empty page that can be used on its own or navigated to within a Frame.
/// </summary>
public sealed partial class CreatePlaylistContentControl : Page, INotifyPropertyChanged
{

	public byte[] Image { get; set; } = null!;

	public string PlaylistName { get; set; } = GetNameCount();

	public string PlaylistDescription { get; set; } = string.Empty;

	private static string GetNameCount()
	{
		var i = App.GetService<SpockifyDbContext>().Playlists.Count();
		var str = $"Nr. {(i + 1)}";
		return $"{"MyPlaylist".GetLocalized()} {str}";
	}

	public Visibility ImageIcon { get; set; } = Visibility.Visible;

	public CreatePlaylistContentControl()
	{
		InitializeComponent();
		ContentDialog?.Closing += ContentDialog_Closing;
	}

	//Save Playlist into Database
	private void ContentDialog_Closing(ContentDialog sender, ContentDialogClosingEventArgs args)
	{
		ContentDialog.Closing -= ContentDialog_Closing;
		var service = App.GetService<PlaylistService>();
		_ = service.CreateAsync(PlaylistName, PlaylistDescription, Image);
	}

	public ContentDialog ContentDialog
	{
		get {
			if (field == null)
			{
				field = new ContentDialog()
				{
					PrimaryButtonText = "Save".GetLocalized(),
					XamlRoot = App.MainWindow.Content.XamlRoot,
					RequestedTheme = App.Settings.ElementTheme,
					Content = this,
					IsPrimaryButtonEnabled = true,
					CloseButtonText = "Cancel".GetLocalized(),
					PrimaryButtonStyle = App.Current.Resources["AccentButtonStyle"] as Style,
				};
				//bugfix for content Dialogs see. https://github.com/microsoft/microsoft-ui-xaml/issues/424
				//Maxwidth is not correct working
				field.Resources["ContentDialogMaxWidth"] = 1080;
			}
			return field;
		}
	}

	public event PropertyChangedEventHandler? PropertyChanged;

	private async void Border_Tapped(object sender, TappedRoutedEventArgs e)
	{

		try
		{
			//TODO: Hier muss noch eine Lösung für URLs rein
			var picker = new FileOpenPicker(App.MainWindow.AppWindow.Id);
			picker.FileTypeFilter.Add(".jpg");
			picker.FileTypeFilter.Add(".png");
			var res = await picker.PickSingleFileAsync();

			if (res != null)
			{
				Image = File.ReadAllBytes(res.Path);
				ImageIcon = Visibility.Collapsed;
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Image)));
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(ImageIcon)));
			}
		}
		catch (Exception)
		{


		}
	}

	private void Border_PointerEntered(object sender, PointerRoutedEventArgs e)
	{
		NoteIcon.Opacity = 0;
		NoteIcon1.Opacity = 1;
	}

	private void Border_PointerExited(object sender, PointerRoutedEventArgs e)
	{
		NoteIcon1.Opacity = 0;
		NoteIcon.Opacity = 1;
	}

	private void TextBox_Loaded(object sender, RoutedEventArgs e)
	{
		var tb = (TextBox)sender;
		tb.Height = tb.ActualHeight;
	}
}
