using System;
using System.Collections.Generic;

namespace Spockify.Models.DBEntity
{
	public class SongEntity
	{
		public Guid Id { get; set; } = Guid.NewGuid();
		public string Title { get; set; } = null!;
		public string Url { get; set; } = null!;
		public string Cover { get; set; } = null!;
		public List<Playlist> Playlists { get; set; } = [];
	}
}
