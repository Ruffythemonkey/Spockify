using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Media.Imaging;
using System;
using System.IO;

namespace Spockify.Converters
{
	public class ImageBytesToImageSourceConverter : IValueConverter
	{
		public object Convert(object value, Type targetType, object parameter, string language)
		{
			var bmp = new BitmapImage();
			if (value is byte[] bytes)
			{

				using MemoryStream ms = new MemoryStream(bytes);
				ms.Position = 0;
				bmp.SetSource(ms.AsRandomAccessStream());
				return bmp;
			}

			//SvgImageSource svg = new(new Uri("ms-appx:///Assets/Note.svg"));
			//return svg;
			return bmp;
		}

		public object ConvertBack(object value, Type targetType, object parameter, string language)
		{
			throw new NotImplementedException();
		}
	}
}
