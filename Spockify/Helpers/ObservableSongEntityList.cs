using Spockify.Extensions;
using Spockify.Models;
using Spockify.Models.DBEntity;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;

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

		public void AddRange(IEnumerable<escsoft.YoutubeMusic.Data.YTEndpointData> datas)
		{
			foreach (var item in datas)
			{
				var a = item.SongEntity(Count + 1);
				a.SortOrder = Count;
				Add(a);
			}
		}

		public void AddRange(IEnumerable<YTMusicRequest> enities)
		{
			foreach (var item in enities)
			{
				var a = item.SongEntity(Count + 1);
				a.SortOrder = Count;
				Add(a);
			}
		}

		public new void Add(SongEntity entity)
		{
			entity.SortOrder = Count + 1;
			base.Add(entity);
		}

		public new void Remove(SongEntity entity)
		{
			int idx = entity.ItemIndex;
			for (int i = 0; i < Count; i++)
			{
				if (this[i].ItemIndex > idx)
				{
					this[i].ItemIndex -= 1;
					this[i].SortOrder -= 1;
				}
			}
			base.Remove(entity);
		}
	}
}
