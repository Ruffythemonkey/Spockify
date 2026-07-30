using System;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using System.Threading.Tasks;

namespace Spockify.Services
{
	public class DataCacheService : INotifyPropertyChanged
	{

		public event PropertyChangedEventHandler? PropertyChanged;
		public DriveInfo Drive { get => field ??= SpockDrive(); } = null!;

		public long TotalCache { get; set => SetProperty(ref field, value); } = 0;

		public long PCache { get; set => SetProperty(ref field, value); } = 0;

		public async Task GetCache()
		{
			var cacheHashes =
				await App.GetService<SongEntityService>()
						 .AllSongEntitiesVIdAsync();

			long totalCache = 0;
			long pCache = 0;

			var info = new DirectoryInfo(AppPaths.FolderSongCaching);

			Parallel.ForEach(
				info.EnumerateFiles("*.cache"),
				file =>
				{
					Interlocked.Add(ref totalCache, file.Length);

					var name = Path.GetFileNameWithoutExtension(file.Name);

					if (cacheHashes.Contains(name))
					{
						Interlocked.Add(ref pCache, file.Length);
					}
				});

			TotalCache = totalCache;
			PCache = pCache;
		}

		private DriveInfo SpockDrive()
		{
			var d = Path.GetPathRoot(AppPaths.FolderSongCaching);
			return DriveInfo
			.GetDrives()
			.First(x => x.Name == d);
		}

		private void SetProperty<T>(ref T field, T value, [CallerMemberName] string propertyName = "")
		{
	
				if (!Equals(field, value))
				{
					field = value;
					PropertyChanged?.Invoke(this, new(propertyName));
				}
			
		}
	}
}
