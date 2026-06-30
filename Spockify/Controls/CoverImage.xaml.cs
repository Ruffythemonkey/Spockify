using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using System.IO;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Spockify.Controls
{
	public sealed partial class CoverImage : UserControl
	{
		public CoverImage()
		{
			InitializeComponent();
		}

		private BitmapImage Converter(byte[] bytes)
		{
			var bmp = new BitmapImage();
			using MemoryStream ms = new MemoryStream(bytes);
			ms.Position = 0;
			bmp.SetSource(ms.AsRandomAccessStream());
			return bmp;
		}

		public byte[] ByteSource
		{
			get { return (byte[])GetValue(ByteSourceProperty); }
			set {
				if (value != null)
					sourceImage.Source = Converter(value);
		
				SetValue(ByteSourceProperty, value);
				SwitchVisiblity();
			}
		}

		// Using a DependencyProperty as the backing store for ByteSource.  This enables animation, styling, binding, etc...
		public static readonly DependencyProperty ByteSourceProperty =
			DependencyProperty.Register(nameof(ByteSource), typeof(byte[]), typeof(CoverImage), new PropertyMetadata(null));

		public ImageSource Source
		{
			get { return (ImageSource)GetValue(SourceProperty); }
			set {
				if (value != null)
					sourceImage.Source = value;
				SetValue(SourceProperty, value);
				SwitchVisiblity();
			}
		}

		// Using a DependencyProperty as the backing store for Source.  This enables animation, styling, binding, etc...
		public static readonly DependencyProperty SourceProperty =
			DependencyProperty.Register(nameof(Source), typeof(ImageSource), typeof(CoverImage), new PropertyMetadata(null));


		public string Icon
		{
			get { return (string)GetValue(IconProperty); }
			set { SetValue(IconProperty, value); SwitchVisiblity(); }
		}

		// Using a DependencyProperty as the backing store for Icon.  This enables animation, styling, binding, etc...
		public static readonly DependencyProperty IconProperty =
			DependencyProperty.Register(nameof(Icon), typeof(string), typeof(CoverImage), new PropertyMetadata("\uE8D6"));

		private void SwitchVisiblity()
		{
			if (Source is null && ByteSource is null)
			{
				sourcePath.Visibility = Visibility.Visible;
				sourceImage.Visibility = Visibility.Collapsed;
			}
			else
			{
				sourcePath.Visibility = Visibility.Collapsed;
				sourceImage.Visibility = Visibility.Visible;
			}
		}
	}
}
