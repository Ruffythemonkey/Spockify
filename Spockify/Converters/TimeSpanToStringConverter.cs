using Microsoft.UI.Xaml.Data;
using System;

namespace Spockify.Converters
{
	public class TimeSpanToStringConverter : IValueConverter
	{
		public object Convert(object value, Type targetType, object parameter, string language)
		{
			if (value is TimeSpan span)
			{
				return span.ToString(@"hh\:mm\:ss");
			}
			return "00:00:00";
		}

		public object ConvertBack(object value, Type targetType, object parameter, string language)
		{
			throw new NotImplementedException();
		}
	}
}
