using Spockify.Extensions;
using Spockify.Interfaces;
using Spockify.Models;
using Spockify.Models.DBEntity;
using Spockify.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Spockify.Helpers;
using Spockify.Views;

namespace Spockify.ViewModels
{
	public partial class SearchViewModel(NavigationService navi) : BaseViewModel, ISongViewModel
	{

		CancellationTokenSource _searchTokenSource = new();

		public ObservableListSongEntity SongEntities = new();

		public ICollection<SongEntity> _SongEntities => SongEntities;

		private string? _cacheSearchString;

		public Playlist? _Playlist => null;

		public override void OnNavigatedTo(object? parameter)
			=> Search(parameter as string);

		public void Search(string? e)
		{

			if (string.IsNullOrWhiteSpace(e))
			{
				_searchTokenSource.Cancel();
				if (navi.FrameType<SearchPage>())
					navi.Navigate<MainPage>();

				return;
			}

			if (_cacheSearchString == e?.ToLower())
				return;

			_cacheSearchString = e?.ToLower();

			if (SongEntities.Count > 0)
				SongEntities.Clear();

			_ = FetchAsync(e!);
		}

		private async Task FetchAsync(string e)
		{
			await _searchTokenSource.CancelAsync();
			_searchTokenSource = new();
			try
			{

				await Task.Delay(250, _searchTokenSource.Token);
				var _searchEngine = new nodeprovider.Helpers.NodeProcess();
				var req = await _searchEngine.Console($"searchscriptv2.js \"{e}\"", _searchTokenSource.Token);

				var data = JsonSerializer.Deserialize<List<YTMusicRequest>>(req);
				_dispatcher.TryEnqueue(() =>
				{
					if (data is List<YTMusicRequest> yTs && yTs.Count > 0)
						SongEntities.AddRange(data);

					App.GetService<PlayerControlViewModel>()
					.SetSongMediaButtonStatus(SongEntities, Enums.StatusFindMode.ById);

				});

			}
			catch (OperationCanceledException)
			{

			}
			catch (Exception)
			{

			}

		}
	}
}
