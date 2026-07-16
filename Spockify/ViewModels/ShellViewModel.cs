using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Spockify.ContentDialogs;
using Spockify.Interfaces;
using Spockify.Services;
using Spockify.Views;
using System;
using System.Threading.Tasks;

namespace Spockify.ViewModels
{
	public partial class ShellViewModel(NavigationService navi, SearchViewModel search) : BaseViewModel
	{

		//public event EventHandler<string>? SearchBoxArgs;

		[ObservableProperty]
		public partial double SideMenuWidth { get; set; } = App.Settings.SideMenuWidth;

		[ObservableProperty]
		public partial string SearchBox { get; set; }


		partial void OnSearchBoxChanged(string value)
			=> GoNavigate();


		[RelayCommand]
		private void QuerySubmitted()
		=> GoNavigate();

		public double SideMenuMaxWidth = App.Settings.SideMenuMaxWidth;
		public double SideMenuMinWidth = App.Settings.SideMenuMinWidth;

		private void GoNavigate()
		{
			if (!string.IsNullOrWhiteSpace(SearchBox) && !navi.FrameType<SearchPage>())
			{
				navi.Navigate<SearchPage>(SearchBox);
			}
			else
			{
				search.Search(SearchBox);
			}
		}
	}
}
