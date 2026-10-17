using Microsoft.UI;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Spockify.Helpers;
using Spockify.Services;
using System;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Spockify
{
	/// <summary>
	/// An empty window that can be used on its own or navigated to within a Frame.
	/// </summary>
	public sealed partial class MainWindow : Window
	{

		public bool IsClosing;

		public MainWindow()
		{
			InitializeComponent();
			OverlappedPresenter presenter = OverlappedPresenter.Create();
			presenter.PreferredMinimumHeight = 645;
			presenter.PreferredMinimumWidth = 1264;
			this.AppWindow.SetPresenter(presenter);

			using var icon = escsoft.Ressources.Image.ImageFromRessource.ResourceFromStream("Spockify.Spockify.ico");
			var hIcon = Win32Interop.GetIconIdFromIcon(Spockify.Image.SkiaIconConverter.CreateHIconFromStream(icon));


			this.AppWindow.SetTaskbarIcon(hIcon);
			this.AppWindow.SetIcon(hIcon);
			this.AppWindow.Closing += AppWindow_Closing;
		}

		private void AppWindow_Closing(AppWindow sender, AppWindowClosingEventArgs args)
		{
			IsClosing = true;
			//update TimeStamp on closing
			App.GetService<LastPlayedService>().UpdateTimeStamp();
			//unload AppPlayer
			App.GetService<AppPlayer>()._mediaPlayer.Stop();
		}
	}
}
