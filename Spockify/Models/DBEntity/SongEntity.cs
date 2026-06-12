using System;

namespace Spockify.Models.DBEntity
{
	public class SongEntity : YTMusicSortBase<SongEntity>
	{
		public Guid PlaylistId { get; set; }
		public Playlist Playlist { get; set; } = null!;

		public SongEntity()
		{ }

		public SongEntity(YTMusicRequest yTMusic)
			=> YTMusicRequest = yTMusic;
	}
}
