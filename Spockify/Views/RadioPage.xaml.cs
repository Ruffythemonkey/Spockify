using CommunityToolkit.WinUI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Spockify.Models.DBEntity;
using Spockify.Services;
using Spockify.ViewModels;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Spockify.Views
{
	/// <summary>
	/// An empty page that can be used on its own or navigated to within a Frame.
	/// </summary>
	public sealed partial class RadioPage : Page
	{

		public RadioViewModel ViewModel { get; set; }

		private bool _isLazyLoading;

		public RadioPage()
		{
			ViewModel = App.GetService<RadioViewModel>();
			InitializeComponent();
		}

		private void ListViewStations_Loaded(object sender, RoutedEventArgs e)
		{
			ListViewStations.FindDescendant<ScrollViewer>()?.ViewChanged += RadioPage_ViewChanged; ;
		}

		private async void RadioPage_ViewChanged(object? sender, ScrollViewerViewChangedEventArgs e)
		{
			if (_isLazyLoading || ViewModel.Finds.Count == 0) return;

			if (sender is ScrollViewer sv && sv.VerticalOffset >= sv.ScrollableHeight - 300)
			{
				_isLazyLoading = true;
				await ViewModel.ScrollSearchRadioStationsAsync();
				_isLazyLoading = false;
			}
		}

		private async void FindRadioStation_QuerySubmitted(AutoSuggestBox sender, AutoSuggestBoxQuerySubmittedEventArgs args)
		{
			await ViewModel.SearchRadionStationsCommand.ExecuteAsync(null);
		}

		private void FavButton_Click(object sender, RoutedEventArgs e)
		{
			FindRadioStation.ItemsSource = ViewModel.dataService.RadioStations;
		}
	}

	public class RadioStationTemplateSelector : DataTemplateSelector
	{
		public DataTemplate AddStation { get; set; } = null!;
		public DataTemplate RemoveStation { get; set; } = null!;
		protected override DataTemplate SelectTemplateCore(object item, DependencyObject container)
		{
			if (item is SongEntity entity && container is ListViewItem listViewItem)
			{
				return App.GetService<RadioDataService>().IsItemExist(entity) ? RemoveStation : AddStation;
			}
			throw new("Template is not type SongEntity");
		}

	}

}
