using SkiaSharp;
using System;
using System.Runtime.InteropServices;

namespace Spockify.Image
{
	/// <summary>
	/// Konvertiert SkiaSharp-Bitmaps (SKBitmap) in Win32 HBITMAP-Handles,
	/// z. B. für Taskbar-Thumbnails, Overlay-Icons oder ITaskbarList3-APIs.
	/// Läuft komplett ohne "unsafe"-Code.
	/// </summary>
	public static class SkiaBitmapConverter
	{
		#region Win32 Interop

		[DllImport("gdi32.dll")]
		private static extern IntPtr CreateDIBSection(
			IntPtr hdc,
			ref BITMAPINFO bmi,
			uint usage,
			out IntPtr bits,
			IntPtr hSection,
			uint offset);

		[DllImport("gdi32.dll")]
		private static extern bool DeleteObject(IntPtr hObject);

		[DllImport("user32.dll")]
		private static extern IntPtr GetDC(IntPtr hwnd);

		[DllImport("user32.dll")]
		private static extern int ReleaseDC(IntPtr hwnd, IntPtr hdc);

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
		private struct BITMAPINFO
		{
			public BITMAPINFOHEADER bmiHeader;
			public uint bmiColors;
		}

		private const uint DIB_RGB_COLORS = 0;
		private const uint BI_RGB = 0;

		#endregion

		/// <summary>
		/// Erstellt ein HBITMAP aus einem SKBitmap, skaliert auf die Zielgröße
		/// (z. B. 32x32 für Icons, oder Thumbnail-Größen für ITaskbarList3).
		/// Das Seitenverhältnis wird beibehalten, das Bild wird zentriert und
		/// mit Transparenz aufgefüllt.
		/// </summary>
		/// <param name="source">Quell-Bitmap (beliebige Größe/Format)</param>
		/// <param name="targetWidth">Zielbreite in Pixeln</param>
		/// <param name="targetHeight">Zielhöhe in Pixeln</param>
		/// <returns>HBITMAP-Handle (muss mit DestroyHBitmap freigegeben werden)</returns>
		public static IntPtr CreateHBitmapFromSkBitmap(SKBitmap source, int targetWidth, int targetHeight)
		{
			if (source == null) throw new ArgumentNullException(nameof(source));
			if (targetWidth <= 0 || targetHeight <= 0)
				throw new ArgumentException("Zielgröße muss größer als 0 sein.");

			using var surface = SKSurface.Create(new SKImageInfo(targetWidth, targetHeight, SKColorType.Bgra8888, SKAlphaType.Premul));
			var canvas = surface.Canvas;
			canvas.Clear(SKColors.Transparent);

			// Seitenverhältnis wahren, zentriert skalieren
			float scale = Math.Min((float)targetWidth / source.Width, (float)targetHeight / source.Height);
			float drawWidth = source.Width * scale;
			float drawHeight = source.Height * scale;
			float offsetX = (targetWidth - drawWidth) / 2f;
			float offsetY = (targetHeight - drawHeight) / 2f;

			using var skImage = SKImage.FromBitmap(source);

			var sampling = new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.Linear);
			var srcRect = new SKRect(0, 0, source.Width, source.Height);
			var destRect = new SKRect(offsetX, offsetY, offsetX + drawWidth, offsetY + drawHeight);

			canvas.DrawImage(skImage, srcRect, destRect, sampling);
			canvas.Flush();

			using var image = surface.Snapshot();
			using var pixmap = image.PeekPixels();

			return CreateHBitmapFromPixmap(pixmap, targetWidth, targetHeight);
		}

		/// <summary>
		/// Erstellt direkt aus Bilddaten (z. B. Datei-Bytes: PNG, JPG, etc.) ein HBITMAP.
		/// </summary>
		public static IntPtr CreateHBitmapFromEncodedData(byte[] encodedImageData, int targetWidth, int targetHeight)
		{
			if (encodedImageData == null) throw new ArgumentNullException(nameof(encodedImageData));

			using var bitmap = SKBitmap.Decode(encodedImageData);
			if (bitmap == null)
				throw new InvalidOperationException("Bilddaten konnten nicht dekodiert werden.");

			return CreateHBitmapFromSkBitmap(bitmap, targetWidth, targetHeight);
		}

		/// <summary>
		/// Erstellt aus einer Bilddatei (Pfad) ein HBITMAP.
		/// </summary>
		public static IntPtr CreateHBitmapFromFile(string filePath, int targetWidth, int targetHeight)
		{
			if (string.IsNullOrWhiteSpace(filePath)) throw new ArgumentNullException(nameof(filePath));

			using var bitmap = SKBitmap.Decode(filePath);
			if (bitmap == null)
				throw new InvalidOperationException($"Datei konnte nicht als Bild dekodiert werden: {filePath}");

			return CreateHBitmapFromSkBitmap(bitmap, targetWidth, targetHeight);
		}

		/// <summary>
		/// Interne Konvertierung von SKPixmap (BGRA8888, Premultiplied) zu HBITMAP via DIB-Section.
		/// Vollständig ohne unsafe-Code (nutzt Marshal.Copy statt Pointer-Arithmetik).
		/// </summary>
		private static IntPtr CreateHBitmapFromPixmap(SKPixmap pixmap, int width, int height)
		{
			var bmi = new BITMAPINFO
			{
				bmiHeader = new BITMAPINFOHEADER
				{
					biSize = (uint)Marshal.SizeOf<BITMAPINFOHEADER>(),
					biWidth = width,
					biHeight = -height, // negativ = top-down DIB (sonst wäre das Bild gespiegelt)
					biPlanes = 1,
					biBitCount = 32,
					biCompression = BI_RGB,
					biSizeImage = 0,
					biXPelsPerMeter = 0,
					biYPelsPerMeter = 0,
					biClrUsed = 0,
					biClrImportant = 0
				},
				bmiColors = 0
			};

			IntPtr screenDc = GetDC(IntPtr.Zero);
			try
			{
				IntPtr hBitmap = CreateDIBSection(screenDc, ref bmi, DIB_RGB_COLORS, out IntPtr bits, IntPtr.Zero, 0);
				if (hBitmap == IntPtr.Zero || bits == IntPtr.Zero)
					throw new InvalidOperationException("CreateDIBSection ist fehlgeschlagen.");

				int rowBytes = width * 4;
				int totalBytes = rowBytes * height;
				var pixelData = new byte[totalBytes];

				if (pixmap.RowBytes == rowBytes)
				{
					// Direkter Bulk-Copy, wenn kein Padding zwischen Zeilen vorhanden ist
					Marshal.Copy(pixmap.GetPixels(), pixelData, 0, totalBytes);
				}
				else
				{
					// Zeilenweise kopieren, falls RowBytes abweicht (z. B. wegen Alignment)
					for (int y = 0; y < height; y++)
					{
						IntPtr srcRowPtr = IntPtr.Add(pixmap.GetPixels(), y * pixmap.RowBytes);
						Marshal.Copy(srcRowPtr, pixelData, y * rowBytes, rowBytes);
					}
				}

				// In den DIB-Speicher (bits) schreiben
				Marshal.Copy(pixelData, 0, bits, totalBytes);

				return hBitmap;
			}
			finally
			{
				ReleaseDC(IntPtr.Zero, screenDc);
			}
		}

		/// <summary>
		/// Gibt ein zuvor erstelltes HBITMAP-Handle frei.
		/// Muss zwingend aufgerufen werden, um GDI-Ressourcen-Lecks zu vermeiden.
		/// </summary>
		public static void DestroyHBitmap(IntPtr hBitmap)
		{
			if (hBitmap != IntPtr.Zero)
				DeleteObject(hBitmap);
		}
	}
}