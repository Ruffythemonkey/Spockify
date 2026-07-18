using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Spockify.Extensions
{
	public static class IEnmuarableExtensions
	{

		/// <summary>
		/// Item with Index Zero based
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <param name="values"></param>
		/// <returns></returns>
		public static IEnumerable<(T item, int index)> WithIndex<T>(this IEnumerable<T> values)
		{
			return values.Select((item, index) => (item, index));
		}

		/// <summary>
		/// Item with Count One based
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <param name="values"></param>
		/// <returns></returns>
		public static IEnumerable<(T item, int index)> WithCount<T>(this IEnumerable<T> values)
		{
			return values.Select((item, index) => (item, index + 1));
		}

		public static T? RandomItem<T>(this IEnumerable<T> source)
		{
			var list = source as IList<T> ?? source.ToList();
			if (list.Count == 0)
			{
				return default;
			}
			return list[Random.Shared.Next(list.Count)];
		}

	}

}
