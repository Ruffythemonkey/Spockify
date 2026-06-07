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
using Spockify.Models.DBEntity;
using CommunityToolkit.Mvvm.Input;
using System.Threading.Tasks;
// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Spockify.ContentDialogs;

/// <summary>
/// An empty page that can be used on its own or navigated to within a Frame.
/// </summary>
public sealed partial class CreatePlaylistContentControl : Page, INotifyPropertyChanged
{

	private readonly Playlist _playlist = new();


	private static string NameGenerator(string? ownname = null)
	{
		HashSet<string> names = App.GetService<IDbContextFactory<SpockifyDbContext>>()
		.CreateDbContext()
		.Playlists
		.Select(x => x.Name)
		.ToHashSet();

		string loca = ownname == null ? "MyPlaylist".GetLocalized()! : ownname;

		if (ownname != null && !names.Contains(ownname))
		{
			return ownname;
		}

		var x = 1;
		while (ownname == null ? names.Contains($"{loca} Nr. {x}") : names.Contains($"{loca}_{x}"))
		{
			x++;
		}
		return ownname == null ? $"{loca} Nr. {x}" : $"{loca}_{x}";
	}

	public Visibility ImageIcon { get; set; } = Visibility.Visible;

	public CreatePlaylistContentControl()
	{
		_playlist.Name = NameGenerator();
		InitializeComponent();
	}


	[RelayCommand]
	private async Task Save()
	{
		var service = App.GetService<PlaylistService>();
		await service.CreateAsync(NameGenerator(_playlist.Name), _playlist.Description, _playlist.Cover);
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
					PrimaryButtonCommand = SaveCommand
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
