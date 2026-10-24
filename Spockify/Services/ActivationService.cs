using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.Windows.Globalization;
using Spockify.Views;
using System.Threading.Tasks;

namespace Spockify.Services
{
	public class ActivationService()
	{
		public readonly static TaskCompletionSource<bool> isReady = new();

		private ShellPage _shellPage = null!;
		public void Init()
		{
			if (_shellPage == null)
			{
				LanguageSwitch();

				//ShellPage
				_shellPage = App.GetService<ShellPage>();

				//ShellPage To Window
				App.MainWindow.Content = _shellPage;

				App.Settings.ChangeTheme();

				App.MainWindow.Activate();

				//MainWindow has Content
				_shellPage.Loaded += WinIsReady;
			}
		}

		private void WinIsReady(object sender, RoutedEventArgs e)
		{
			((Page)sender).Loaded -= WinIsReady;
			isReady.SetResult(true);
			App.GetService<TaskbarManagerService>();
			App.GetService<LastPlayedService>().Init();
			_ = App.GetService<RadioDataService>().LoadRadiosFromDbAsync();
		}

		private void LanguageSwitch()
		{
			if (App.Settings.SelectedLanguage is string lng)
			{
				ApplicationLanguages.PrimaryLanguageOverride = lng;
				App.ReloadResources();
			}
		}
	}
}
