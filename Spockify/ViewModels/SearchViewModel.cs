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
using escsoft.YoutubeMusic;
using escsoft.YoutubeMusic.Data;

namespace Spockify.ViewModels
{
	public partial class SearchViewModel(NavigationService navi) : BaseViewModel, ISongViewModel
	{

		CancellationTokenSource _searchTokenSource = new();

		SemaphoreSlim _lazySlim = new(1, 1);

		public ObservableListSongEntity SongEntities { get; } = new();

		private YTRequestData? _data;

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

				_data = await Youtubebei.FetchDataAsync(e, cancellationToken: _searchTokenSource.Token);

				_dispatcher.TryEnqueue(() =>
				{
					if (_data.YTEndpoints.Count > 0)
						SongEntities.AddRange(_data.YTEndpoints);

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

		public async Task LazyLoadDataAsync()
		{
			try
			{
				await _lazySlim.WaitAsync(_searchTokenSource.Token);
				if (_data is not null && _data.CanNext)
				{
					_data = await Youtubebei.FetchDataAsync(_data, cancellationToken: _searchTokenSource.Token);
					_dispatcher.TryEnqueue(() =>
					{
						if (_data.YTEndpoints.Count > 0)
						{
							SongEntities.AddRange(_data.YTEndpoints);
						}
					});
				}

			}
			catch (OperationCanceledException)
			{ }
			finally
			{
				_lazySlim.Release();
			}
		}
	}
}
