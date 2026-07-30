using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Imaging;
using Spockify.Extensions;
using Spockify.Models;
using Spockify.Models.DBEntity;
using Spockify.Services;
using System;
using System.Collections.ObjectModel;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Threading;
using System.Threading.Tasks;

namespace Spockify.ViewModels
{
	public partial class OptionsViewModel : BaseViewModel
	{
		public int StyleIndex => (int)App.Settings.ElementTheme;

		private SemaphoreSlim _diskSlim = new(1, 1);

		public readonly BitmapImage SpockifyIcon = escsoft.Ressources.Image.ImageFromRessource.FromAssets("SpockifyIcon.png");

		public string? Version = FileVersionInfo
		.GetVersionInfo(Environment.ProcessPath!)?.ProductVersion;

		public DataCacheService DataCache = App.GetService<DataCacheService>();

		public ObservableCollection<Analytics> Analytics { get; set; } = [];

		public static double AnalitycsCount;

		public override void OnNavigatedTo(object? parameter)
		{
			_ = GetAnalyticsAsync();
			_ = GetDiskInfosAsync();
		}

		private async Task GetDiskInfosAsync()
		{
			try
			{
				await _diskSlim.WaitAsync();
				await DataCache.GetCache();
			}
			catch (Exception ex)
			{
				ex.UiErrorMessage();
			}finally{ _diskSlim.Release(); }
		}

		private async Task GetAnalyticsAsync()
		{
			try
			{
				var data = await App.Analytics.GetAnalyticsAsync();
				_dispatcher.TryEnqueue(() => 
				{
					AnalitycsCount = data.Sum(x => x.Count);
					Analytics.ClearAndAddRange(data);
				});
			}
			catch (Exception ex)
			{

				ex.UiErrorMessage();
			}
		}

		public static double AnalyticsPercent(double d)
		=> d / AnalitycsCount * 100;

	}
}
