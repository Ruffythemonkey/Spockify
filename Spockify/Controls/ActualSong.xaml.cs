using Microsoft.UI.Xaml.Controls;
using Spockify.ViewModels;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Spockify.Controls
{
	public sealed partial class ActualSong : UserControl
	{

		PlayerControlViewModel ViewModel { get; }
		public ActualSong()
		{
			ViewModel = App.GetService<PlayerControlViewModel>();
			InitializeComponent();
		}

	}
}
