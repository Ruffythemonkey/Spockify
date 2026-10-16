using Microsoft.EntityFrameworkCore;
using Riok.Mapperly.Abstractions;
using System;
using System.ComponentModel.DataAnnotations.Schema;

namespace Spockify.Models.DBEntity
{

	[Mapper]
	public static partial class SongSnapshotMapper
	{
		public static partial SongSnapshot ToSnapshot(this SongEntity entity);
		public static partial SongEntity ToSongEntity(this SongSnapshot snapshot);
	}

	[Owned]
	public class SongSnapshot : SongEntity {}

	public class LastPlayed : Base<LastPlayed>
	{
		public TimeSpan PlayeredTime { get; set; } = TimeSpan.Zero;
		public SongSnapshot? SongEntity { get; set; }
	}
}
