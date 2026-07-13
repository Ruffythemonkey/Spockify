using System;
using System.Collections.Generic;
using System.Text;

namespace Spockify.ViewModels
{
	public partial class OptionsViewModel : BaseViewModel
	{
		public int StyleIndex => (int)App.Settings.ElementTheme;

	}
}
