using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Data;
using System;

namespace Spockify.Converters
{
	public class DoubleToGridLengthConverter : IValueConverter
	{
		public object Convert(object value, Type targetType, object parameter, string language)
		{
			if (value is double d)
			{
				return new GridLength(d);
			}
			throw new NotImplementedException();
		}

		public object ConvertBack(object value, Type targetType, object parameter, string language)
		{
			if (value is GridLength length)
			{
				return length.Value;
			}

			throw new NotImplementedException();
		}
	}
}
