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
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Windows.Graphics.Printing.PrintSupport;
using Spockify.Models.DBEntity;
using CommunityToolkit.Mvvm.Input;
using System.Threading.Tasks;
// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Spockify.ContentDialogs;

/// <summary>
/// An empty page that can be used on its own or navigated to within a Frame.
/// </summary>
public sealed partial class EditPlaylistContentControl : Page, INotifyPropertyChanged
{

	// clone from a db Playlist
	private readonly Playlist _playlist;

	private readonly Playlist _binPlaylist;

	private async Task PlaylistNameDuplicatesCorrection()
	{
		var names = await App.GetService<IDbContextFactory<SpockifyDbContext>>().CreateDbContext()
		.Playlists.Select(x=> new {x.Id,x.Name}).ToHashSetAsync();


		if (names.Any(x=> (x.Name == _playlist.Name && x.Id != _playlist.Id)))
		{
			var x = 1;
			while (names.Any(x => x.Name == $"{_playlist.Name}_{x}"))
			{
				x++;
			}
			_playlist.Name = $"{_playlist.Name}{x}";
		}
	}

	public Visibility ImageIcon { get; set; }

	public EditPlaylistContentControl(Playlist playlist)
	{
		_binPlaylist = playlist;
		_playlist = playlist.DeepClone(); //new(){ Cover = playlist.Cover,Name = playlist.Name,Description = playlist.Description};
		ImageIcon = _playlist.Cover is null ? Visibility.Visible : Visibility.Collapsed;
		InitializeComponent();
	}


	[RelayCommand]
	private async Task Update()
	{
		var service = App.GetService<PlaylistService>();
		await PlaylistNameDuplicatesCorrection();
		await service.UpdatePlaylistAsync(_playlist);
		App.MainWindow.DispatcherQueue.TryEnqueue(() => 
		{
			_binPlaylist.Name = _playlist.Name;
			_binPlaylist.Description = _playlist.Description;
			_binPlaylist.Cover = _playlist.Cover;
		});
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
					PrimaryButtonCommand = this.UpdateCommand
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
				_playlist.Cover = Spockify.Image.ImageHelper.Resize(res.Path, (int)CoverImage.Width, (int)CoverImage.Height); //File.ReadAllBytes(res.Path);
				ImageIcon = Visibility.Collapsed;
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(_playlist)));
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
