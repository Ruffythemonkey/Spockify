using System.Collections.Generic;

namespace Spockify.Extensions
{
	public static class ListExtensions
	{

		public static void ClearAndAddRange<T>(this List<T> values, IEnumerable<T> Range)
		{
			values.Clear();
			values.AddRange(Range);
		}

	}
}
