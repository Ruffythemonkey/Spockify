using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Spockify.ContentDialogs;
using Spockify.Services;
using System;
using System.Threading.Tasks;

namespace Spockify.ViewModels
{
	public partial class ShellViewModel() : BaseViewModel
	{

		public event EventHandler<string>? SearchBoxArgs;

		[ObservableProperty]
		public partial string SearchBox { get; set; }

		partial void OnSearchBoxChanged(string value)
			=> SearchBoxArgs?.Invoke(this, value);

	}
}
