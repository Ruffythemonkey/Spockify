using System.IO;

namespace Spockify
{
	public static class AppPaths
	{
		public static string FileDatabase { get => field ??= LocalDataAppPath.LocalDataFile("Data/spocky.db"); } = null!;

		public static string FolderSongCaching { get => field ??= LocalDataAppPath.LocalDataFile($"data/cache/"); } = null!;

		public static string UserAgent { get; } = "Mozilla/5.0 (Windows NT 10.0; Win64; x64; rv:154.0) Gecko/20100101 Firefox/154.0";
	}
}
