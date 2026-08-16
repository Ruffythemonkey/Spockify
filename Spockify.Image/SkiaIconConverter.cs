using System;
using System.IO;
using System.Runtime.InteropServices;
using SkiaSharp;

namespace Spockify.Image
{
	public static class SkiaIconConverter
	{
		[StructLayout(LayoutKind.Sequential)]
		private struct BITMAPINFOHEADER
		{
			public uint biSize;
			public int biWidth;
			public int biHeight;
			public ushort biPlanes;
			public ushort biBitCount;
			public uint biCompression;
			public uint biSizeImage;
			public int biXPelsPerMeter;
			public int biYPelsPerMeter;
			public uint biClrUsed;
			public uint biClrImportant;
		}

		[StructLayout(LayoutKind.Sequential)]
		private struct ICONINFO
		{
			public bool fIcon;
			public uint xHotspot;
			public uint yHotspot;
			public IntPtr hbmMask;
			public IntPtr hbmColor;
		}

		private const uint BI_RGB = 0;
		private const int DIB_RGB_COLORS = 0;

		[DllImport("gdi32.dll", SetLastError = true)]
		private static extern IntPtr CreateDIBSection(
			IntPtr hdc, ref BITMAPINFOHEADER bmi, uint usage,
			out IntPtr ppvBits, IntPtr hSection, uint offset);

		[DllImport("gdi32.dll", SetLastError = true)]
		private static extern IntPtr CreateBitmap(int nWidth, int nHeight, uint nPlanes, uint nBitCount, IntPtr lpBits);

		[DllImport("gdi32.dll")]
		private static extern bool DeleteObject(IntPtr hObject);

		[DllImport("user32.dll", SetLastError = true)]
		private static extern IntPtr CreateIconIndirect(ref ICONINFO piconinfo);

		[DllImport("user32.dll")]
		private static extern IntPtr GetDC(IntPtr hWnd);

		[DllImport("user32.dll")]
		private static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);

		[DllImport("user32.dll", SetLastError = true)]
		public static extern bool DestroyIcon(IntPtr hIcon);

		/// <summary>
		/// Lädt ein PNG (Datei, Stream, Byte-Array – beliebige SkiaSharp-Quelle) und erzeugt ein HICON.
		/// </summary>
		public static IntPtr CreateHIconFromPngFile(string path, int targetSize = 32)
		{
			using var stream = File.OpenRead(path);
			return CreateHIconFromStream(stream, targetSize);
		}

		public static IntPtr CreateHIconFromStream(Stream pngStream, int targetSize = 32)
		{
			using var original = SKBitmap.Decode(pngStream);
			if (original == null)
				throw new InvalidOperationException("PNG konnte nicht dekodiert werden.");

			return CreateHIconFromSKBitmap(original, targetSize);
		}

		public static IntPtr CreateHIconFromSKBitmap(SKBitmap source, int targetSize = 32)
		{
			var info = new SKImageInfo(targetSize, targetSize, SKColorType.Bgra8888, SKAlphaType.Premul);

			using var scaled = new SKBitmap(info);
			using (var canvas = new SKCanvas(scaled))
			{
				canvas.Clear(SKColors.Transparent);
				using var srcImage = SKImage.FromBitmap(source);
				var sampling = new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.Linear);
				canvas.DrawImage(srcImage, new SKRect(0, 0, targetSize, targetSize), sampling);
			}

			int width = scaled.Width;
			int height = scaled.Height;

			var bmi = new BITMAPINFOHEADER
			{
				biSize = (uint)Marshal.SizeOf<BITMAPINFOHEADER>(),
				biWidth = width,
				biHeight = -height,
				biPlanes = 1,
				biBitCount = 32,
				biCompression = BI_RGB
			};

			IntPtr screenDC = GetDC(IntPtr.Zero);
			IntPtr hbmColor;
			IntPtr pBits;

			try
			{
				hbmColor = CreateDIBSection(screenDC, ref bmi, DIB_RGB_COLORS, out pBits, IntPtr.Zero, 0);
			}
			finally
			{
				ReleaseDC(IntPtr.Zero, screenDC);
			}

			if (hbmColor == IntPtr.Zero)
				throw new InvalidOperationException("CreateDIBSection fehlgeschlagen.");

			// Pixel-Daten sicher (ohne unsafe) kopieren
			int rowBytes = width * 4;
			byte[] rowBuffer = new byte[rowBytes];

			// GetPixels() liefert IntPtr, RowBytes kann > width*4 sein (Padding) -> zeilenweise kopieren
			IntPtr srcBasePtr = scaled.GetPixels();

			for (int y = 0; y < height; y++)
			{
				IntPtr srcRowPtr = IntPtr.Add(srcBasePtr, y * scaled.RowBytes);
				Marshal.Copy(srcRowPtr, rowBuffer, 0, rowBytes);

				IntPtr dstRowPtr = IntPtr.Add(pBits, y * rowBytes);
				Marshal.Copy(rowBuffer, 0, dstRowPtr, rowBytes);
			}

			IntPtr hbmMask = CreateBitmap(width, height, 1, 1, IntPtr.Zero);

			var iconInfo = new ICONINFO
			{
				fIcon = true,
				xHotspot = 0,
				yHotspot = 0,
				hbmMask = hbmMask,
				hbmColor = hbmColor
			};

			IntPtr hIcon = CreateIconIndirect(ref iconInfo);

			DeleteObject(hbmColor);
			DeleteObject(hbmMask);

			if (hIcon == IntPtr.Zero)
				throw new InvalidOperationException("CreateIconIndirect fehlgeschlagen.");

			return hIcon;
		}
	}
}