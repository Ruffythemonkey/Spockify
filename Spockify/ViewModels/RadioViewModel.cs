using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.WinUI;
using Microsoft.UI.Xaml.Controls;
using RadioBrowserApi;
using RadioBrowserApi.Models;
using Spockify.Extensions;
using Spockify.Models.DBEntity;
using Spockify.Services;
using Spockify.Views;
using System.Collections.ObjectModel;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;

namespace Spockify.ViewModels
{
	public partial class RadioViewModel : BaseViewModel
	{
		private bool _isEol;
		public string? Country { get; set; }
		public string? Tag { get; set; }
		public string? Speaking { get; set; }
		public string RadioName { get; set; } = string.Empty;
		public SearchQuery SearchQuery = new();
		public readonly RadioDataService dataService;

		public RadioViewModel(RadioDataService dataService)
		{
			this.dataService = dataService;
		}

		public ObservableCollection<SongEntity> Finds { get; set; } = new();

		[RelayCommand]
		public async Task SearchRadionStations()
		{
			if (string.IsNullOrWhiteSpace(RadioName))
				return;

			SetSearchQueryData();
			_dispatcher.TryEnqueue(() => Finds.Clear());
			await InternalSearchingAsync();
		}

		[RelayCommand]
		public async Task AddStation(Button entity)
		{
			if (entity.DataContext is SongEntity song)
			{
				await dataService.AddRadioToDbAsync(song);
				var lvi = entity.FindAscendant<ListViewItem>();
				if (lvi?.ContentTemplateSelector is RadioStationTemplateSelector selector)
				{
					lvi.ContentTemplate = selector.RemoveStation;
				}
			}
		}

		[RelayCommand]
		public async Task RemoveStation(Button entity)
		{
			if (entity.DataContext is SongEntity song)
			{
				await dataService.RemoveRadioFromDbAsync(song);
				var lvi = entity.FindAscendant<ListViewItem>();
				if (lvi?.ContentTemplateSelector is RadioStationTemplateSelector selector)
				{
					lvi.ContentTemplate = selector.AddStation;
				}
			}
		}

		[RelayCommand]
		public void GetFavoriteStations() => Finds.ClearAndAddRange(dataService.RadioStations);

		private async Task InternalSearchingAsync()
		{
			try
			{
				using HttpClient http = App.Http();
				var data = await RadioBrowserClient.SearchAsync(SearchQuery, http);

				//data = data.Where(x => !dataService.IsItemExist(x.Url)).ToList();

				//switch for repeat seraching
				_isEol = data.Count == 0;

				//dispatch and clear and add to finds
				_dispatcher.TryEnqueue(() => Finds.AddRange(data.ToSongEntityList()));

			}
			catch (System.Exception ex)
			{
				ex.UiErrorMessage();
			}
		}

		public async Task ScrollSearchRadioStationsAsync()
		{
			if (_isEol)
				return;

			SearchQuery.Offset += SearchQuery.Limit + 1;
			await InternalSearchingAsync();
		}

		private void SetSearchQueryData()
		{
			SearchQuery.Limit = 20;
			SearchQuery.Offset = 0;
			SearchQuery.Country = Country;
			SearchQuery.Name = RadioName;
			SearchQuery.Tag = Tag;
			SearchQuery.Language = Speaking;
			_isEol = false;
		}

	}
}
