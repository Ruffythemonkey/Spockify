using CommunityToolkit.Mvvm.ComponentModel;
using Spockify.Services;
using System;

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
