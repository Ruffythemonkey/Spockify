using Spockify.Extensions;
using Spockify.Models;
using Spockify.Models.DBEntity;
using System;
using System.Collections.ObjectModel;
using System.Linq;
using System.Threading.Tasks;

namespace Spockify.ViewModels
{
	public partial class OptionsViewModel : BaseViewModel
	{
		public int StyleIndex => (int)App.Settings.ElementTheme;

		public AppSettings Data { get; } = App.Settings;

		public ObservableCollection<Analytics> Analytics { get; set; } = [];

		public static double AnalitycsCount;

		public override void OnNavigatedTo(object? parameter)
		{
			_ = GetAnalyticsAsync();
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
