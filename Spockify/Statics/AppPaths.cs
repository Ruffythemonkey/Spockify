using System.IO;

namespace Spockify.Statics
{
	public static class AppPaths
	{
		public static string FileDatabase { get => field ??= LocalDataAppPath.LocalDataFile("Data/spocky.db"); } = null!;

		public static string FolderSongCaching { get => field ??= LocalDataAppPath.LocalDataFile($"data/cache/"); } = null!;

		public static string UserAgent { get; } = "Spockify/1.0 (App)";
	}
}
