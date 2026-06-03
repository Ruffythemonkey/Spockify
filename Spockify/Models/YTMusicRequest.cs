namespace Spockify.Models
{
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
	}
}
