using System;
using System.Collections.Generic;

namespace Spockify.Models.DBEntity
{
	public class MainEntity
	{
		public Guid Id { get; set; } = Guid.NewGuid();
		public string User { get; set; } = null!;
		public byte[] UserPicture { get; set; } = null!;
		public string UserSecret { get; set; } = null!;
		public Guid LastPlayedSong { get; set; } 
		public int LastPlayedSongTime { get; set; }
		public List<SongEntity> SongEntities { get; set; } = [];
		public List<Playlist> Playlists { get; set; } = [];
	}
}
