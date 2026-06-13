using Microsoft.EntityFrameworkCore;
using Spockify.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace Spockify.Models.DBEntity
{
	[Index(nameof(Name), IsUnique = true)]
	public class Playlist : SortBase<Playlist>
	{
		
		[Required, MaxLength(30), UiPropChange]
		public string Name { get; set; } = string.Empty;
		
		[UiPropChange]
		public string Description { get; set; } = string.Empty;
		
		[UiPropChange]
		public byte[]? Cover { get; set; }
		
		public Guid LastPlayedSong { get; set; }
		
		public List<SongEntity> SongEntities { get; set; } = new();

		[UiPropChange]
		public SortingEnum Sorting { get; set 
		=> SetProperty(ref field, value,
		() => Helpers.SortSongEntitiesHelper.SortSongEntities(this)); } = SortingEnum.User;
	
	}
}
