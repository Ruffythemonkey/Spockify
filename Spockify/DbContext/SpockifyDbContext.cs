using Microsoft.EntityFrameworkCore;
using Spockify.Models.DBEntity;

namespace Spockify
{
	public class SpockifyDbContext(DbContextOptions<SpockifyDbContext> options) : DbContext(options)
	{
		public DbSet<MainEntity> MainEntities { get; set; }
		public DbSet<SongEntity> SongEntities { get; set; }
		public DbSet<Playlist> Playlists { get; set; }
		public DbSet<Analytics> Analytics { get; set; }
		public DbSet<LastPlayed> LastPlayeds { get; set; }
	}
}
