using System;
using System.Collections.Generic;
using System.Linq;

namespace Spockify.Models.DBEntity
{
	public class SongEntity : SongEntityViewItem<SongEntity>
	{
		public Guid PlaylistId { get; set; }
		public Playlist Playlist { get; set; } = null!;

		/// <summary>
		/// Tracktitle
		/// </summary>
		public string Title { get; set; } = null!;

		/// <summary>
		/// $"https://music.youtube.com/watch?v={videoId}"
		/// </summary>
		public string VideoId { get; set; } = null!;

		/// <summary>
		/// Image Cover url
		/// </summary>
		public string Thumbnail { get; set; } = null!;

		/// <summary>
		/// Additional Information
		/// </summary>
		public string Additional { get; set; } = null!;

		public string Playtime { get; set; } = null!;

		public SongEntity()
		{ }

		public SongEntity(YTMusicRequest yTMusic)
		{
			Title = yTMusic.title;
			VideoId = yTMusic.videoId;
			Thumbnail = yTMusic.thumbnail;
			Playtime = yTMusic.playtime;
			Additional = yTMusic.addition;
		}
	}
}
