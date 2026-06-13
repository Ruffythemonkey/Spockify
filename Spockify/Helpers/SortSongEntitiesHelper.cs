using Spockify.Extensions;
using Spockify.Models.DBEntity;
using Spockify.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;

namespace Spockify.Helpers
{
	public static class SortSongEntitiesHelper
	{


		public static void SortSongEntities(Playlist playlist, List<SongEntity>? entities = null)
		{
			var service = App.GetService<SongEntityService>();

			var x = entities == null ? service.SongEntities.SortPlaylist(playlist)
			: entities.SortPlaylist(playlist);

			var l = x.Select((item, index) => (item, index + 1)).ToList();

			service.SongEntities.Clear();

			var SongObservable = service.SongEntities as ObservableCollection<SongEntity>;

			foreach (var (item, index) in l)
			{
				item.ItemIndex = index;
				SongObservable.Add(item);
			}
		}

	}
}
