using System;

namespace Spockify.Extensions
{
	public static class LongExtensions
	{

		public static double ToGigabyte(this long data)
		=> Convert.ToDouble(data) / 1024.0 / 1024.0 / 1024.0;

		public static double ToMegabyte(this long data)
		=> Convert.ToDouble(data) / 1024.0 / 1024.0;

		public static string ToGigabyteString(this long data)
		=> ToGigabyte(data).ToString("F2");

		public static string ToMegabyteString(this long data)
		=> ToMegabyte(data).ToString("F2");

	}
}
