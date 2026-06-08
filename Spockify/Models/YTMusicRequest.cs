using Microsoft.EntityFrameworkCore;
using System;

namespace Spockify.Models
{
	[Owned]
	public class YTMusicRequest
	{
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
