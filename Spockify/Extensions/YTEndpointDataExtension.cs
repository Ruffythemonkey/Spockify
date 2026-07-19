using escsoft.YoutubeMusic.Data;
using Spockify.Models.DBEntity;

namespace Spockify.Extensions
{
	public static class YTEndpointDataExtension
	{

		/// <summary>
		/// Create new SongEntity and Set ItemIndex
		/// </summary>
		/// <param name="yTMusic"></param>
		/// <returns></returns>
		public static SongEntity SongEntity(this YTEndpointData yTMusic, int ItemIndex)
			=> new(yTMusic) { ItemIndex = ItemIndex };

	}
}
