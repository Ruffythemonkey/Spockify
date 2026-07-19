using Spockify.Models;

namespace Spockify.ViewModels
{
	public partial class OptionsViewModel : BaseViewModel
	{
		public int StyleIndex => (int)App.Settings.ElementTheme;

		public AppSettings Data { get; } = App.Settings;
	}
}
