using Microsoft.UI.Xaml.Controls;

namespace Spockify.Extensions
{
    public static class FrameExtensions
    {
		public static object? GetPageViewModel(this Frame frame) 
			=> frame?.Content?.GetType().GetProperty("ViewModel")?.GetValue(frame.Content, null);

		public static string? GetPageName(this Frame frame)
			=>  frame?.Content?.GetType()?.Name;
	}
}
