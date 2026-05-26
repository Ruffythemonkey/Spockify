using System;
using System.Collections.Generic;

namespace Spockify.Models.DBEntity
{
	public class Playlist
	{
		public Guid Id { get; set; } = Guid.NewGuid();
		public string Name { get; set; } = null!;
		public byte[] Cover { get; set; } = null!;
		public Guid LastPlayedSong { get; set; }
		public List<SongEntity> SongEntities { get; set; } = [];
	}
}
