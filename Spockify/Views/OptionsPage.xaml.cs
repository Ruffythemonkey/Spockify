using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using Spockify.ViewModels;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Spockify.Views
{
	/// <summary>
	/// An empty page that can be used on its own or navigated to within a Frame.
	/// </summary>
	public sealed partial class OptionsPage : Page
	{
		OptionsViewModel ViewModel { get; }
		public OptionsPage()
		{
			ViewModel = App.GetService<OptionsViewModel>();
			InitializeComponent();
		}


		private void ComboBox_DropDownClosed(object sender, object e)
		{
			if (sender is ComboBox box)
			{
				App.Settings.ElementTheme = Enum.GetValues<ElementTheme>()[box.SelectedIndex];
			}

		}

		private void TextBox_FocusDisengaged(Control sender, FocusDisengagedEventArgs args)
		{

        }

		private void TextBox_LostFocus(object sender, RoutedEventArgs e)
		{
			var x = App.Settings.CookieBrowserProfile;

		}
	}
}
