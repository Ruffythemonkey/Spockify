using CommunityToolkit.Mvvm.Input;
using Spockify.Extensions;
using System.Net.Http;
using System.Threading.Tasks;
using RadioBrowserApi;
using RadioBrowserApi.Models;
using System.Collections.ObjectModel;
using Spockify.Models.DBEntity;
using System.Linq;

namespace Spockify.ViewModels
{
	public partial class RadioViewModel : BaseViewModel
	{

		public string? Country { get; set; }
		public string? Tag { get; set; }
		public string? Speaking { get; set; }
		public string RadioName { get; set; } = string.Empty;
		public SearchQuery SearchQuery = new();
		public ObservableCollection<SongEntity> Finds { get; set; } = new();


		[RelayCommand]
		public async Task SearchRadionStations()
		{
			SetSearchQueryData();
			await InternalSearching();
		}

		private async Task InternalSearching()
		{
			try
			{
				using HttpClient http = App.Http();
				var data = await RadioBrowserClient.SearchAsync(SearchQuery, http);

				var query = data.Select(StationDtoToSongEntity).ToList();
				//dispatch and clear and add to finds
				_dispatcher.TryEnqueue(() =>Finds.ClearAndAddRange(query));

			}
			catch (System.Exception ex)
			{
				ex.UiErrorMessage();
			}
		}

		public async Task ScrollSearchRadioStations()
		{
			SearchQuery.Offset += SearchQuery.Limit + 1;
			await InternalSearching();
		}

		private SongEntity StationDtoToSongEntity(StationDto dto)
		{
			return new SongEntity()
			{
				Thumbnail = dto.Logo ?? "",
				Title = dto.Name,
				VideoId = dto.Url
			};
		}

		private void SetSearchQueryData()
		{
			SearchQuery.Limit = 20;
			SearchQuery.Offset = 0;
			SearchQuery.Country = Country;
			SearchQuery.Name = RadioName;
			SearchQuery.Tag = Tag;
			SearchQuery.Language = Speaking;
		}

	}
}
