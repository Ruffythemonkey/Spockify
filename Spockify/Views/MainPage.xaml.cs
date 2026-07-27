using CommunityToolkit.WinUI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Spockify.Helpers;
using Spockify.Models.DBEntity;
using Spockify.Services;
using Spockify.ViewModels;
using System;
using System.Text.Json;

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

		private  void PlayGrid_Click(object sender, RoutedEventArgs e)
		{
			if (sender is Button button && button.DataContext is SongEntity entity)
			{
				App.GetService<SongListManagerService>().MediaButtonExchange(entity);
			}
		}

		private void GridView_DragItemsStarting(object sender, DragItemsStartingEventArgs e)
		{
			if (e.Items[0] is SongEntity entity)
			{
				var j = JsonSerializer.Serialize(entity);
				e.Data.SetText(j);
				App.GetService<DragAndDropInstanceHelper>().ReOrderItems = false;
			}
		}

		private void GridView_DragItemsCompleted(ListViewBase sender, DragItemsCompletedEventArgs args)
		{
			App.GetService<DragAndDropInstanceHelper>().ReOrderItems = true;
		}

	}
}
