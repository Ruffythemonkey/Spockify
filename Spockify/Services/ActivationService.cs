using Spockify.Views;

namespace Spockify.Services
{
	public class ActivationService()
	{
		private ShellPage _shellPage = null!;
		public void Init()
		{
			if (_shellPage == null)
			{
				//ShellPage
				_shellPage = App.GetService<ShellPage>();
				
				//ShellPage To Window
				App.MainWindow.Content = _shellPage;

				App.Settings.ChangeTheme();

				App.MainWindow.Activate();
			
			}
		}

	}
}
