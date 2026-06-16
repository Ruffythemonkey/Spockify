using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace Spockify.Extensions
{
	public static class ObservableCollectionExtensions
	{
		public static void AddRange<T>(this ObservableCollection<T> values, IList<T> Tlist)
		{
			foreach (var item in Tlist) values.Add(item);
		}

		public static void ClearAndAddRange<T>(this ObservableCollection<T> values,IList<T> Tlist)
		{
			values.Clear();
			values.AddRange(Tlist);
		}
	}
}
