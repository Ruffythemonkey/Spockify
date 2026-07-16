using Spockify.Helpers;
using Spockify.Models.DBEntity;
using System.Collections.Generic;

namespace Spockify.Interfaces
{
	public interface ISongViewModel
	{
		public ObservableListSongEntity SongEntities { get; }
		public Playlist? _Playlist { get; }
	}
}
