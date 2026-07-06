using System;

namespace Spockify.Models
{
	public class YTMusicRequest
	{

		/// <summary>
		/// song artist
		/// </summary>
		public string artist { get; set; } = null!;

		/// <summary>
		/// song Album
		/// </summary>
		public string album { get; set; } = null!;

		/// <summary>
		/// Tracktitle
		/// </summary>
		public string title { get; set; } = null!;

		/// <summary>
		/// $"https://music.youtube.com/watch?v={videoId}"
		/// </summary>
		public string videoId { get; set; } = null!;

		/// <summary>
		/// Image Cover url
		/// </summary>
		public string thumbnail { get; set; } = null!;

		/// <summary>
		/// Songlenght
		/// </summary>
		public string playtime { get; set; } = null!;

		public override bool Equals(object? obj)
		{
			return obj is YTMusicRequest request &&
				   videoId == request.videoId;
		}

		public override int GetHashCode()
		{
			return HashCode.Combine(videoId);
		}
	}
}
