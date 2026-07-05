using Spockify.Models.DBEntity;
using System.Collections.Generic;

namespace Spockify.Interfaces
{
	public interface ISongViewModel
	{
		public ICollection<SongEntity> _SongEntities { get; }
		public Playlist? _Playlist { get; }
	}
}
