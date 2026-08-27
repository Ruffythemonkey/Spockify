using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.WinUI;
using CommunityToolkit.WinUI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using Spockify.Enums;
using Spockify.Extensions;
using Spockify.ViewModels;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Threading.Tasks;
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
		public OptionsViewModel ViewModel { get; }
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

		private void ToggleButton_Click(object sender, RoutedEventArgs e)
		{


			if (sender is ToggleButton b && b.IsChecked is bool IsChecked && b.Content is string str)
			{
				if (IsChecked)
				{
					App.Settings.Tags.Add(str);
				}
				else
				{
					if (App.Settings.Tags.Count <= 2)
					{
						App.AppInfo.Message("Info",
						string.Format("TagsTooFew".GetLocalized()!, "2")
						, autoclose: TimeSpan.FromSeconds(3));

						App.AppInfo.Open();
						b.IsChecked = true;
						return;
					}
					App.Settings.Tags.Remove(str);
				}
				App.Settings.Save();
			}

		}

		private void ToggleButton_Loaded(object sender, RoutedEventArgs e)
		{
			if (sender is ToggleButton button && button.Content is string str)
			{
				button.IsChecked = App.Settings.Tags.Contains(str);
			}
		}

		private void UpdateComboBox_Loaded(object sender, RoutedEventArgs e)
		{
			UpdateComboBox.ItemsSource = App.Settings.CheckforUpdate.GetLocalizationStrings();
			UpdateComboBox.SelectedIndex = ((int)App.Settings.CheckforUpdate);
		}

		private async void UpdateComboBox_DropDownClosed(object sender, object e)
		{
			App.Settings.CheckforUpdate = ((UpdateTime)UpdateComboBox.SelectedIndex);
			await App.Settings.UpdateCheck();
		}

		[RelayCommand]
		private async Task UpdateCheck()
		{
			try
			{
				await App.Settings.UpdateCheck(true);
			}
			catch (Exception ex)
			{
				ex.UiErrorMessage();
			}
		}

	}
}
