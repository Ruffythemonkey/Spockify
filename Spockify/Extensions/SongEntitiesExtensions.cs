using Spockify.Models.DBEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using Spockify.Enums;

namespace Spockify.Extensions
{
	public static class SongEntitiesExtensions
	{


		/// <summary>
		/// Apply sorting based on playlist.Sorting only when loading from the database.
		/// </summary>
		/// <param name="entities"></param>
		/// <param name="playlist"></param>
		/// <returns></returns>
		public static IOrderedEnumerable<SongEntity> SortPlaylist(this IEnumerable<SongEntity> entities, Playlist playlist)
		{
			return playlist.Sorting switch
			{
				SortingEnum.User => entities.OrderBy(x => x.SortOrder),

				SortingEnum.Title => entities.OrderBy(x => x.YTMusicRequest.title),
				SortingEnum.Added => entities.OrderBy(x => x.TimeStamp),
				SortingEnum.Artist => entities.OrderBy(x => x.YTMusicRequest.addition.First()),
				_ => entities.OrderBy(x => x.SortOrder)
			};
		}

	}
}
