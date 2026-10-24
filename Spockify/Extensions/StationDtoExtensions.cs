using RadioBrowserApi;
using Spockify.Models.DBEntity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;

namespace Spockify.Extensions
{
	public static class StationDtoExtensions
	{
		public static SongEntity ToSongEntity(this StationDto dto)
		{
			return new SongEntity()
			{
				PlaylistId = AppIds._radioId,
				Thumbnail = dto.Logo ?? "",
				Artist = string.Empty,
				Album = string.Empty,
				Playtime = string.Empty,
				Title = dto.Name,
				VideoId = dto.Url
			};
		}

		public static List<SongEntity> ToSongEntityList(this IEnumerable<StationDto> dtos)
			=> dtos.Select(ToSongEntity).ToList();

	}
}
