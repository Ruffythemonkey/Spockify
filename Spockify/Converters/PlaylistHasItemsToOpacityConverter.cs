using Microsoft.UI.Xaml.Data;
using System;

namespace Spockify.Converters
{
	public class PlaylistHasItemsToOpacityConverter : IValueConverter
	{
		public object Convert(object value, Type targetType, object parameter, string language)
		{
			if (value is bool b)
			{
				return b ? 1 : 0;
			}
			throw new NotImplementedException();
		}

		public object ConvertBack(object value, Type targetType, object parameter, string language)
		{
			throw new NotImplementedException();
		}
	}
}
