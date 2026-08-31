using CommunityToolkit.WinUI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Spockify.Services;
using Spockify.ViewModels;
using Windows.System;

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

		KeyEventHandler _previewKeyDown;

		public ShellPage()
		{
			ViewModel = App.GetService<ShellViewModel>();
			InitializeComponent();

			App.MainWindow.ExtendsContentIntoTitleBar = true;


			//first navigate
			App.GetService<NavigationService>().SetMainFrame(navFrame);
			App.GetService<NavigationService>().Navigate<MainPage>();
			App.GetService<InfoService>().SetInfoBar(AppInfoBar);


			_previewKeyDown = new(Root_KeyDown);
			this.AddHandler(
			UIElement.PreviewKeyDownEvent,
			_previewKeyDown,
			handledEventsToo: true);
		}

		private void Root_KeyDown(object sender, Microsoft.UI.Xaml.Input.KeyRoutedEventArgs e)
		{

			//Disable User Tab
			if (e.Key is VirtualKey.Tab)
				e.Handled = true;

			//Enhanced for TextBoxes
			if (e.OriginalSource is TextBox)
				return;

			switch (e.Key)
			{
				case VirtualKey.Space:
					App.GetService<PlayerControlViewModel>().PlayPauseCommand.Execute(null);
					e.Handled = true;
					break;

				case (VirtualKey)179: // Media Play/Pause
					App.GetService<PlayerControlViewModel>().PlayPauseCommand.Execute(null);
					e.Handled = true;
					break;

				case (VirtualKey)176: // Media Next Track
					App.GetService<PlayerControlViewModel>().UiNextPlayCommand.Execute(null);
					e.Handled = true;
					break;

				case (VirtualKey)177: // Media Previous Track
					App.GetService<PlayerControlViewModel>().UiPreviousPlayCommand.Execute(null);
					e.Handled = true;
					break;

				case (VirtualKey)175: // Volume Up

					e.Handled = true;
					break;

				case (VirtualKey)174: // Volume Down

					e.Handled = true;
					break;
			}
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

		private void Page_Unloaded(object sender, RoutedEventArgs e)
		{
			if (App.MainWindow is MainWindow window && window.IsClosing)
			{
				return;
			}

			if (App.MainWindow.Content != this)
			{
				this.RemoveHandler(UIElement.PreviewKeyDownEvent, _previewKeyDown);
			}
		}
	}
}
