using Spockify.Models.DBEntity;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Spockify.Helpers
{
	public class ObservableListSongEntity : ObservableCollection<SongEntity>
	{

		public void BaseAdd(SongEntity entity)
		=> base.Add(entity);

		public void BaseRemove(SongEntity entity)
		=> base.Remove(entity);

		public void AddRange(IEnumerable<SongEntity> entities)
		{
			foreach (var item in entities)
			{
				item.SortOrder = Count + 1;
				Add(item);
			}
		}

		public new void Add(SongEntity entity)
		{
			entity.SortOrder = Count + 1;
			base.Add(entity);
		}

		public new void Remove(SongEntity entity)
		{
			for (int i = entity.SortOrder; i < Count; i++)
			{
				this[i].SortOrder -= 1;
			}
			base.Remove(entity);
		}
	}
}
