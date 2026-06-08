using System;

namespace Spockify.Models.DBEntity
{
	public abstract class YTMusicSortBase<T> :SortBase<T> where T : class
	{
		public YTMusicRequest YTMusicRequest { get; set; } = null!;
	}
}
