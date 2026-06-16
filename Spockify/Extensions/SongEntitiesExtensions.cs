using Spockify.Models.DBEntity;
using System.Collections.Generic;
using System.Linq;
using Spockify.Enums;
using CommunityToolkit.WinUI.Collections;
using System.Collections.ObjectModel;

namespace Spockify.Extensions
{
	public static class SongEntitiesExtensions
	{
		public static void SongOrder(this ObservableCollection<SongEntity> view, SortDirection direction, SortingEnum sorting)
		{
			var queryList = (view as IEnumerable<SongEntity>).SongOrder(direction, sorting);
			view.ClearAndAddRange(queryList);
		}

		public static List<SongEntity> SongOrder(this IEnumerable<SongEntity> view, SortDirection direction, SortingEnum sorting)
		{

			IOrderedEnumerable<SongEntity> query = sorting switch
			{
				SortingEnum.User => direction == SortDirection.Descending
				? view.OrderByDescending(x => x.SortOrder)
				: view.OrderBy(x => x.SortOrder),
				SortingEnum.Added => direction == SortDirection.Descending
				? view.OrderByDescending(x => x.TimeStamp)
				: view.OrderBy(x => x.TimeStamp),
				SortingEnum.Artist => direction == SortDirection.Descending
				? view.OrderByDescending(x => x.Additional)
				: view.OrderBy(x => x.Additional),
				SortingEnum.Title => direction == SortDirection.Descending
				? view.OrderByDescending(x => x.Title)
				: view.OrderBy(x => x.Title),
				_ => view.OrderBy(x => x.SortOrder)
			};

			var queryList = query.ToList();
			SetItemIndex(queryList, direction);
			return queryList;
		}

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
			{
				entities[i].ItemIndex = i + 1;
				entities[i].PropChange(nameof(SongEntity.ItemIndex));
			}
		}

		private static void SetItemIndexAsc(IList<SongEntity> entities)
		{
			for (int i = 0; i < entities.Count; i++)
			{
				entities[i].ItemIndex = i + 1;
				entities[i].PropChange(nameof(SongEntity.ItemIndex));
			}
		}

	}
}
