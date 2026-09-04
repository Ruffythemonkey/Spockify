using Microsoft.UI.Xaml.Data;
using Spockify.Enums;
using System;

namespace Spockify.Converters
{
	public class GlyphCalculatorPlayPause : IValueConverter
	{
		public object Convert(object value, Type targetType, object parameter, string language)
		{
			if (value is null)
			{
				return "\uE768";
			}

			if (value is SongEntityState state)
			{
				return state == SongEntityState.Playing ? "\uE769" : "\uE768";
			}
			throw new InvalidCastException($"value type: {value.GetType().Name} cannot cast to SongEntityState");
		}

		public object ConvertBack(object value, Type targetType, object parameter, string language)
		{
			throw new NotImplementedException();
		}
	}
}
