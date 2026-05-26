using Microsoft.UI.Input;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using Windows.Foundation;
using Windows.Graphics;

namespace Spockify.Helpers
{
	public static class NonClientPointerHelper
	{
		private static InputNonClientPointerSource? _nonClientPointerSource;

		public static void SetNonClientPointer(UIElement element)
		{
			if (_nonClientPointerSource is null)
				_nonClientPointerSource = InputNonClientPointerSource
					.GetForWindowId(App.MainWindow.AppWindow.Id);

			element.PointerEntered += Element_PointerEntered;
		}
		public static void RemoveNonClientPointer(UIElement element)
		{
			element.PointerEntered -= Element_PointerEntered;
		}
		private static void Element_PointerEntered(object sender, Microsoft.UI.Xaml.Input.PointerRoutedEventArgs e)
		{
			if (sender is UIElement element)
			{
				UpdateRegions(element);
			}
		}
		private static void UpdateRegions(UIElement element)
		{
			GeneralTransform transform =
				element.TransformToVisual(null);

			FrameworkElement fe = (FrameworkElement)element;

			Rect bounds = transform.TransformBounds(
				new Rect(
					0,
					0,
					fe.ActualWidth,
					fe.ActualHeight));

			var scale = element.XamlRoot
				.RasterizationScale;

			var rect = new RectInt32
			{
				X = (int)(bounds.X * scale),
				Y = (int)(bounds.Y * scale),
				Width = (int)(bounds.Width * scale),
				Height = (int)(bounds.Height * scale)
			};

			_nonClientPointerSource!.SetRegionRects(
				NonClientRegionKind.Passthrough,
				new[] { rect });
		}
	}
}
