using CommunityToolkit.WinUI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Spockify.Services;
using Spockify.ViewModels;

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
			App.GetService<InfoService>().SetInfoBar(AppInfoBar);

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

		private void FindBox_Loaded(object sender, RoutedEventArgs e)
		{
			((UIElement)sender).FindDescendant<TextBox>()?.IsSpellCheckEnabled = false;
        }

		private void TextBlock_Loaded(object sender, RoutedEventArgs e)
		{
			PulseAnimation.Begin();
        }

		//private void Page_Unloaded(object sender, RoutedEventArgs e)
		//{
		//	if (App.MainWindow.Content != this)
		//	{
		//		navFrame = null;
			
			
		//	}
		//}
	}
}
