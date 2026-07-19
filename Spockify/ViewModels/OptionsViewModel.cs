using CommunityToolkit.Mvvm.ComponentModel;
using Spockify.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Spockify.ViewModels
{
	public partial class OptionsViewModel : BaseViewModel
	{
		public int StyleIndex => (int)App.Settings.ElementTheme;

		public AppSettings Data { get; } = App.Settings;

		//public string Cookie { get => App.Settings.CookieBrowserProfile; set => App.Settings.CookieBrowserProfile = value; }

	}
}
