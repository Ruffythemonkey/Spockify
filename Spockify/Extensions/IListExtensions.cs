using System;
using System.Collections.Generic;
using System.Text;

namespace Spockify.Extensions
{
	public static class IListExtensions
	{
		public static void Shuffle<T>(IList<T> list)
		{
			for (int i = list.Count - 1; i > 0; i--)
			{
				int j = Random.Shared.Next(i + 1);
				(list[i], list[j]) = (list[j], list[i]);
			}
		}
	}
}
