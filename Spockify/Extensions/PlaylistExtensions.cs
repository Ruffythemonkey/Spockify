using Spockify.Models;
using Spockify.Models.DBEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Spockify.Extensions
{
	public static class PlaylistExtensions
	{

		public static IEnumerable<YTMusicRequest> GetYTMusicRequests(this Playlist playlist)
		=> playlist.SongEntities.Select(x => x.YTMusicRequest);
	}
}
