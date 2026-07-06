using Microsoft.UI.Xaml;

namespace Spockify.Helpers
{
	public static class XDataHelper
	{

		public static object GetXData(DependencyObject obj)
		{
			return (object)obj.GetValue(XDataProperty);
		}

		public static void SetXData(DependencyObject obj, object value)
		{
			obj.SetValue(XDataProperty, value);
		}

		// Using a DependencyProperty as the backing store for XData.  This enables animation, styling, binding, etc...
		public static readonly DependencyProperty XDataProperty =
			DependencyProperty.RegisterAttached("XData", typeof(object), typeof(XDataHelper), new PropertyMetadata(null));
	}
}
