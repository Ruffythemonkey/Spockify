using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Data;
using System;

namespace Spockify.Converters
{
	public class VisibiltyInvertConverter : IValueConverter
	{
		public object Convert(object value, Type targetType, object parameter, string language)
		{
			if (value is TextBlock block)
			{
				return block.Visibility == Visibility.Visible ? Visibility.Collapsed : Visibility.Collapsed;
			}
			return Visibility.Collapsed;
			//throw new NotImplementedException();
		}

		public object ConvertBack(object value, Type targetType, object parameter, string language)
		{
			throw new NotImplementedException();
		}
	}
}
