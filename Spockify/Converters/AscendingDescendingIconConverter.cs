using CommunityToolkit.WinUI.Collections;
using Microsoft.UI.Xaml.Data;
using System;

namespace Spockify.Converters
{
	public class AscendingDescendingIconConverter : IValueConverter
	{
		public object Convert(object value, Type targetType, object parameter, string language)
		{
			if (value is SortDirection s)
				return s == SortDirection.Ascending ? "\uE74B" : "\uE74A";

			throw new NotImplementedException();
		}

		public object ConvertBack(object value, Type targetType, object parameter, string language)
		{
			throw new NotImplementedException();
		}
	}
}
