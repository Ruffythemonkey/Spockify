using Microsoft.UI.Xaml.Data;
using System;

namespace Spockify.Converters
{
	public class TimeToDoubleConverter : IValueConverter
	{
		public object Convert(object value, Type targetType, object parameter, string language)
			=> value is TimeSpan ts ? ts.TotalSeconds : 0d;

		public object ConvertBack(object value, Type targetType, object parameter, string language)
			=> value is double d ? TimeSpan.FromSeconds(d) : TimeSpan.Zero;
	}
}
