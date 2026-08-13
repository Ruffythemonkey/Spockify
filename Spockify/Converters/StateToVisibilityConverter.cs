using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Data;
using Spockify.Controls.MediaButton;
using System;
using System.Collections.Generic;
using System.Text;

namespace Spockify.Converters
{
	public class StateToVisibilityConverter : IValueConverter
	{
		public object Convert(object value, Type targetType, object parameter, string language)
		{
			var current = (MediaButtonState)value;
			var target = Enum.Parse<MediaButtonState>((string)parameter);
			return current == target ? Visibility.Visible : Visibility.Collapsed;
		}

		public object ConvertBack(object value, Type targetType, object parameter, string language)
		{
			throw new NotImplementedException();
		}
	}
}
