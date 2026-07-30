using Spockify.Extensions;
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

		#region Propertys
		public DriveInfo Drive { get => field ??= SpockDrive(); } = null!;

		public long TotalCache { get; set => SetProperty(ref field, value, TotalCacheChanged); } = 0;

		public long PCache { get; set => SetProperty(ref field, value, PCacheChanged); } = 0;

		public string TotalCacheString { get => TotalCache.ToGigabyteString(); }
		public string PCacheString { get => PCache.ToGigabyteString(); }
		#endregion

		#region Property Methodes
		private void TotalCacheChanged()
		{
			PropertyChanged?.Invoke(this, new(nameof(TotalCacheString)));
		}

		private void PCacheChanged()
		{
			PropertyChanged?.Invoke(this, new(nameof(PCacheString)));
		}
		#endregion

		#region Methodes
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

		private void SetProperty<T>(ref T field, T value, Action? propChanged = null, [CallerMemberName] string propertyName = "")
		{

			if (!Equals(field, value))
			{
				field = value;
				propChanged?.Invoke();
				PropertyChanged?.Invoke(this, new(propertyName));
			}

		}
		#endregion
	}
}
