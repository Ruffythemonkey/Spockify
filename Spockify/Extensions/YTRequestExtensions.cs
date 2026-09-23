using Spockify.Models;
using Spockify.Models.DBEntity;

namespace Spockify.Extensions
{
	public static class YTRequestExtensions
	{

		/// <summary>
		/// Create new SongEntity
		/// </summary>
		/// <param name="yTMusic"></param>
		/// <returns></returns>
		public static SongEntity SongEntity(this YTMusicRequest yTMusic)
			=> new(yTMusic);

		/// <summary>
		/// Create new SongEntity and Set ItemIndex
		/// </summary>
		/// <param name="yTMusic"></param>
		/// <returns></returns>
		public static SongEntity SongEntity(this YTMusicRequest yTMusic, int ItemIndex)
			=> new(yTMusic) { ItemIndex = ItemIndex };

	}
}
