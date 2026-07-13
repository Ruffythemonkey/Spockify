using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Spockify.ContentDialogs;
using Spockify.Services;
using Spockify.Views;
using System;
using System.Threading.Tasks;

namespace Spockify.ViewModels
{
	public partial class ShellViewModel(NavigationService navi) : BaseViewModel
	{

		//public event EventHandler<string>? SearchBoxArgs;

		[ObservableProperty]
		public partial double SideMenuWidth { get; set; } = App.Settings.SideMenuWidth;

		[ObservableProperty]
		public partial string SearchBox { get; set; }


		partial void OnSearchBoxChanged(string value)
			=> navi.Navigate<SearchPage>(value);


		[RelayCommand]
		private void QuerySubmitted()
		=> navi.Navigate<SearchPage>(SearchBox);

		public double SideMenuMaxWidth = App.Settings.SideMenuMaxWidth;
		public double SideMenuMinWidth = App.Settings.SideMenuMinWidth;
		

	}
}
