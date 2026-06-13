using Spockify.Models.DBEntity;
using System;
using System.Collections.Generic;
using System.Text;

namespace Spockify.Models
{
	public class SongEntityViewItem
	{
		public SongEntityViewItem(SongEntity entity, int ItemIndex)
		{
			this.ItemIndex = ItemIndex;
			SongEntity = entity;
		}

		public SongEntity SongEntity { get; set; }
		public int ItemIndex { get; set; }


	}
}
