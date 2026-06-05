using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Spockify.Models.DBEntity
{
	[Index(nameof(Name), IsUnique = true)]
	public class Playlist
	{
		public Guid Id { get; set; } = Guid.NewGuid();
		
		[Required, MaxLength(30)]
		public string Name { get; set; } = null!;
		public string Description { get; set; } = null!;
		public byte[]? Cover { get; set; } 
		public Guid LastPlayedSong { get; set; }
		public List<SongEntity> SongEntities { get; set; } = new();
	}
}
