using CommunityToolkit.WinUI;
using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using Microsoft.UI.Xaml.Shapes;
using Spockify.Models.DBEntity;
using Spockify.ViewModels;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;
using Windows.UI;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Spockify.Views
{
	/// <summary>
	/// An empty page that can be used on its own or navigated to within a Frame.
	/// </summary>
	public sealed partial class MainPage : Page
	{
		public MainPageViewModel ViewModel { get; set; }
		public MainPage()
		{
			ViewModel = App.GetService<MainPageViewModel>();
			InitializeComponent();
		}

		private void Border_PointerEntered(object sender, PointerRoutedEventArgs e)
		{
			var x = ((UIElement)sender).FindDescendant("PlayGrid");
			Animations.Animations.OpacityFade(1, x, TimeSpan.FromMilliseconds(200));
		}

		private void Border_PointerExited(object sender, PointerRoutedEventArgs e)
		{
			var x = ((UIElement)sender).FindDescendant("PlayGrid");
			Animations.Animations.OpacityFade(0, x, TimeSpan.FromMilliseconds(200));
		}

		private async void PlayGrid_Click(object sender, RoutedEventArgs e)
		{
			if (sender is Button button && button.DataContext is SongEntity entity)
			{
				await App.GetService<PlayerControlViewModel>().SetSource(entity);
			}
		}

	}
}
