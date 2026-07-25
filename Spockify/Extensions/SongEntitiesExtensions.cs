using Spockify.Models.DBEntity;
using System.Collections.Generic;
using System.Linq;
using Spockify.Enums;
using System.Collections.ObjectModel;
using Spockify.Services;
using escsoft.YoutubeMusic.Data;
using Microsoft.UI.System;

namespace Spockify.Extensions
{
	public static class SongEntitiesExtensions
	{

		public static void TrySortOrder(this ObservableCollection<SongEntity> songs)
		{
			var p = App.GetService<PlaylistService>().Playlists.FirstOrDefault(x => x.Id == songs.FirstOrDefault()?.PlaylistId);
			if (p is Playlist playlist)
			{
				songs.SongOrder(p.SortDirection, p.Sorting);
			}

		}
		public static void SongOrder(this ObservableCollection<SongEntity> view, SortDirection direction, Sortings sorting)
		{
			var queryList = (view as IEnumerable<SongEntity>).SongOrder(direction, sorting);
			view.ClearAndAddRange(queryList);
		}

		public static List<SongEntity> SongOrder(this IEnumerable<SongEntity> view, SortDirection direction, Sortings sorting)
		{

			IOrderedEnumerable<SongEntity> query = sorting switch
			{
				Sortings.User => direction == SortDirection.Descending
				? view.OrderByDescending(x => x.SortOrder)
				: view.OrderBy(x => x.SortOrder),
				Sortings.Added => direction == SortDirection.Descending
				? view.OrderByDescending(x => x.TimeStamp)
				: view.OrderBy(x => x.TimeStamp),
				Sortings.Artist => direction == SortDirection.Descending
				? view.OrderByDescending(x => x.Artist)
				: view.OrderBy(x => x.Artist),
				Sortings.Title => direction == SortDirection.Descending
				? view.OrderByDescending(x => x.Title)
				: view.OrderBy(x => x.Title),
				_ => view.OrderBy(x => x.SortOrder)
			};

			var queryList = query.ToList();
			SetItemIndex(queryList, direction);
			return queryList;
		}

		/// <summary>
		/// Only by User own Sorting!
		/// </summary>
		/// <param name="view"></param>
		/// <param name="direction"></param>
		public static void SetOnReorderItems(this ObservableCollection<SongEntity> view, SortDirection direction)
		{
			if (direction == SortDirection.Descending)
			{
				for (int i = view.Count - 1; i >= 0; i--)
				{
					view[i].SortOrder = i + 1;
				}
			}
			else
			{
				for (int i = 0; i < view.Count; i++)
				{
					view[i].SortOrder = i + 1;
				}
			}

			SetItemIndex(view, direction);
		}

		private static void SetItemIndex(IList<SongEntity> entities, SortDirection direction)
		{
			if (direction == SortDirection.Ascending)
				SetItemIndexAsc(entities);
			else
				SetItemIndexDsc(entities);
		}

		private static void SetItemIndexDsc(IList<SongEntity> entities)
		{
			for (int i = entities.Count - 1; i >= 0; i--)
				entities[i].ItemIndex = i + 1;
		}

		private static void SetItemIndexAsc(IList<SongEntity> entities)
		{
			for (int i = 0; i < entities.Count; i++)
				entities[i].ItemIndex = i + 1;
		}

		public static List<SongEntity> ToSongEntitys(this YTRequestData data)
		{
			List<SongEntity> songs = new();
			foreach (var item in data.YTEndpoints)
			{
				songs.Add(new(item));
			}
			return songs;
		}

		public static List<SongEntity> ToSongEntitys(this IEnumerable<YTEndpointData> datas)
		=> datas.Select(x => new SongEntity(x)).ToList();


	}
}
