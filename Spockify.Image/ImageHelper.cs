using Microsoft.UI.Xaml.Media.Imaging;
using SkiaSharp;
using System;
using System.Diagnostics;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Threading.Tasks;
using Windows.Storage.Streams;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Spockify.Image
{
	public static class ImageHelper
	{

		public static async Task<BitmapImage> GlyphToBitmapImageAsync(
		string glyph,
		int imageSize = 64)
		{
			using var bitmap = new SKBitmap(imageSize, imageSize);
			using var canvas = new SKCanvas(bitmap);

			canvas.Clear(SKColors.Transparent);

			using var typeface = SKTypeface.FromFamilyName("Segoe Fluent Icons");

			using var font = new SKFont(typeface, imageSize * 0.75f);

			using var paint = new SKPaint
			{
				Color = SKColors.Black,
				IsAntialias = true
			};

			font.MeasureText(glyph, out var bounds, paint);

			float x = (imageSize - bounds.Width) / 2f - bounds.Left;
			float y = (imageSize - bounds.Height) / 2f - bounds.Top;

			canvas.DrawText(
				glyph,
				x,
				y,
				SKTextAlign.Left,
				font,
				paint);

			using var image = SKImage.FromBitmap(bitmap);
			using var data = image.Encode(SKEncodedImageFormat.Png, 100);

			var stream = new InMemoryRandomAccessStream();

			await stream.WriteAsync(data.ToArray().AsBuffer());
			stream.Seek(0);

			var bitmapImage = new BitmapImage();
			await bitmapImage.SetSourceAsync(stream);

			return bitmapImage;
		}

		public static string GlyphToPathDataSvg(string glyph, string fontFamilyName = "Segoe Fluent Icons")
		{
			using var typeface = SKTypeface.FromFamilyName(fontFamilyName);
			using var font = new SKFont(typeface, 100);

			ushort glyphId = font.GetGlyphs(glyph)[0];

			using SKPath path = font.GetGlyphPath(glyphId);

			var bounds = path.Bounds;


			var matrix = SKMatrix.CreateTranslation(-bounds.Left, -bounds.Top);

			path.Transform(matrix);

			var ret = path.ToSvgPathData();

			

			return path.ToSvgPathData();
		}

		public static byte[] Resize(string filepath,int width,int height){
			using var original = SKBitmap.Decode(filepath);

			using var resized = original.Resize(
				new SKImageInfo(width, height),SKSamplingOptions.Default);

			using var image = SKImage.FromBitmap(resized);
			using var data = image.Encode(SKEncodedImageFormat.Png, 100);

			return data.ToArray();
		}
	}
}
