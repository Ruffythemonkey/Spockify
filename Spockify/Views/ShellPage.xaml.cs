using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Spockify.Services;
using Spockify.ViewModels;
using System;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Spockify.Views
{
	/// <summary>
	/// An empty page that can be used on its own or navigated to within a Frame.
	/// </summary>
	public sealed partial class ShellPage : Page
	{
		ShellViewModel ViewModel { get; }
		public ShellPage()
		{
			ViewModel = App.GetService<ShellViewModel>();
			InitializeComponent();

			App.MainWindow.ExtendsContentIntoTitleBar = true;
			

			//first navigate
			App.GetService<NavigationService>().SetMainFrame(navFrame);
			App.GetService<NavigationService>().Navigate<MainPage>();
		}


		private async void Page_Loaded(object sender, RoutedEventArgs e)
		{
			ContentDialogs.EnviromentLoadingContentDialog envUpgrade = new();
			await envUpgrade.ContentDialog.ShowAsync();

			//TODO: Hier muss noch geschaut werden ob das Enviroment bei einem Fehler geladen ist
			FindBox.IsEnabled = true;
		}

		private void Button_Click(object sender, RoutedEventArgs e)
		{
			App.GetService<NavigationService>().Navigate<MainPage>();
        }

		private void GridSplitter_ManipulationCompleted(object sender, Microsoft.UI.Xaml.Input.ManipulationCompletedRoutedEventArgs e)
		{
			App.Settings.SideMenuWidth = ViewModel.SideMenuWidth;
		}

		private void OptionsButton_Click(object sender, RoutedEventArgs e)
		{
			App.GetService<NavigationService>().Navigate<OptionsPage>();
		}
	}
}
