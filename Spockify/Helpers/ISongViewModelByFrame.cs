using Spockify.Interfaces;
using Spockify.Models.DBEntity;
using Spockify.Services;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace Spockify.Helpers
{
	public static class ISongViewModelByFrame
	{
		public static ISongViewModel? Get() => App.GetService<NavigationService>().FrameViewModel() as ISongViewModel;
		public static SongEntity? Get(SongEntity entity) => Get()?._SongEntities.FirstOrDefault(x => x.Id == entity.Id);
		public static ICollection<SongEntity>? Get(Playlist playlist) => Equals(playlist, Get()?._Playlist) ? Get()?._SongEntities : null;

	}
}
