using Microsoft.UI.Input;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.Xaml.Interactivity;
using Windows.Foundation;
using Windows.Graphics;

namespace Spockify.Behavior;

public class NonClientPassthroughBehavior : Behavior<FrameworkElement>
{
	private static InputNonClientPointerSource? _inputSource;

	protected override void OnAttached()
	{
		base.OnAttached();

		if (_inputSource is null)
		{
			_inputSource = InputNonClientPointerSource
				.GetForWindowId(App.MainWindow.AppWindow.Id);
		}

		AssociatedObject.Loaded += OnLoaded;
		AssociatedObject.PointerEntered += OnChanged;
		AssociatedObject.PointerExited += ClearClientRect;
	
	}

	private void ClearClientRect(object sender, PointerRoutedEventArgs e)
	{
		_inputSource!.ClearRegionRects(NonClientRegionKind.Passthrough);
	}

	protected override void OnDetaching()
	{
		base.OnDetaching();

		AssociatedObject.Loaded -= OnLoaded;
		AssociatedObject.PointerEntered -= OnChanged;
		AssociatedObject.PointerExited -= ClearClientRect;
	}

	private void OnLoaded(object sender, RoutedEventArgs e)
	{
		UpdateRegion();
	}

	private void OnChanged(object sender, object e)
	{
		UpdateRegion();
	}

	private void UpdateRegion()
	{
		if (AssociatedObject.XamlRoot is null)
			return;

		GeneralTransform transform =
			AssociatedObject.TransformToVisual(null);

		Rect bounds = transform.TransformBounds(
			new Rect(
				0,
				0,
				AssociatedObject.ActualWidth,
				AssociatedObject.ActualHeight));

		double scale =
			AssociatedObject.XamlRoot.RasterizationScale;

		RectInt32 rect = new()
		{
			X = (int)(bounds.X * scale),
			Y = (int)(bounds.Y * scale),
			Width = (int)(bounds.Width * scale),
			Height = (int)(bounds.Height * scale)
		};

		_inputSource!.SetRegionRects(
			NonClientRegionKind.Passthrough,
			new[] { rect });
	}
}