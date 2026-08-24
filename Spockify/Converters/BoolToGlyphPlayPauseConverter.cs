using Microsoft.UI.Xaml.Data;
using System;
using System.Collections.Generic;
using System.Text;

namespace Spockify.Converters
{
	public class BoolToGlyphPlayPauseConverter : IValueConverter
	{
		public object Convert(object value, Type targetType, object parameter, string language)
		{
			if (value is bool IsPlaying)
			{
				return IsPlaying ? "\uE769" : "\uE768";
			}
			throw new NotImplementedException();
		}

		public object ConvertBack(object value, Type targetType, object parameter, string language)
		{
			throw new NotImplementedException();
		}
	}
}
