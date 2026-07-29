using Spockify.Models.DBEntity;
using Spockify.Services;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Spockify.Helpers
{
	public class ObservableListSongEntity : ObservableCollection<SongEntity>
	{

		private void Changed()
		{
			App.GetService<SongListManagerService>().ExchangeView();
		}
		
		public void AddRange(IEnumerable<SongEntity> datas)
		{
			foreach (var item in datas)
			{
				AddWithoutChanged(item);
			}
			Changed();
		}

		public void AddRange(IEnumerable<escsoft.YoutubeMusic.Data.YTEndpointData> datas)
		{
			foreach (var item in datas)
			{
				AddWithoutChanged(new SongEntity(item));
			}
			Changed();
		}

		public void ClearAndAddRange(IEnumerable<SongEntity> entities)
		{
			this.Clear();
			this.AddRange(entities);
		}

		private void AddWithoutChanged(SongEntity entity)
		{
			entity.SortOrder = entity.SortOrder == -1 ? Count + 1 : entity.SortOrder;
			entity.ItemIndex = Count + 1;
			base.Add(entity);
		}

		public new void Add(SongEntity entity)
		{
			entity.SortOrder = entity.SortOrder == -1 ? Count + 1 : entity.SortOrder;
			entity.ItemIndex = Count + 1;
			base.Add(entity);
			Changed();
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
			Changed();
		}


	}
}
