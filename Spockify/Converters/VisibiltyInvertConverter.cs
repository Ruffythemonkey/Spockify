using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Data;
using System;

namespace Spockify.Converters
{
	public class VisibiltyInvertConverter : IValueConverter
	{
		public object Convert(object value, Type targetType, object parameter, string language)
		{
			if (value is UIElement block)
			{
				return block.Visibility == Visibility.Visible ? Visibility.Collapsed : Visibility.Visible;
			}
			throw new InvalidCastException("is not UIElement");
		}

		public object ConvertBack(object value, Type targetType, object parameter, string language)
		{
			throw new NotImplementedException();
		}
	}
}
