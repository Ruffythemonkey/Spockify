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
		/// Song Artist
		/// </summary>
		public string Artist { get; set; } = null!;

		/// <summary>
		/// Song Album
		/// </summary>
		public string Album { get; set; } = null!;

		/// <summary>
		/// Track length
		/// </summary>
		public string Playtime { get; set; } = null!;

		public SongEntity()
		{ }

		public SongEntity(YTMusicRequest yTMusic)
		{
			Title = yTMusic.title;
			VideoId = yTMusic.videoId;
			Thumbnail = yTMusic.thumbnail;
			Playtime = yTMusic.playtime;
			//Todo 2 or more artist break with " & "
			Artist = yTMusic.artist;
			//Todo 2 or more albums break with " - "
			Album = yTMusic.album;
		}

		public SongEntity(escsoft.YoutubeMusic.Data.YTEndpointData data)
		{
			Title = data.title;
			VideoId = data.videoId;
			Thumbnail = data.thumbnail;
			Playtime = data.playtime;
			Artist = data.artist;
			Album = data.album;
		}
	}
}
