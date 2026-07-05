using Spockify.Interfaces;
using Spockify.Services;

namespace Spockify.Helpers
{
	public static class ISongViewModelByFrame
	{
		public static ISongViewModel? Get() => App.GetService<NavigationService>().FrameViewModel() as ISongViewModel;
	}
}
