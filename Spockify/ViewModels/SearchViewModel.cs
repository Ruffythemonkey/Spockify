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

namespace Spockify.ViewModels
{
	public partial class SearchViewModel() : BaseViewModel, ISongViewModel
	{

		CancellationTokenSource _searchTokenSource = new();

		private List<SongEntity> _cacheSongs = new();

		public ICollection<SongEntity> _SongEntities => _cacheSongs;

		private string? _cacheSearchString;

		public Playlist? _Playlist => null;

		public override void OnNavigatedTo(object? parameter)
			=> Search(parameter as string);

		private void Search(string? e)
		{
			if (_cacheSearchString == e)
				return;
			_cacheSearchString = e;
			

			if (SongEntityService.SongEntities.Count > 0)
				SongEntityService.SongEntities.Clear();

			if (string.IsNullOrWhiteSpace(e))
			{
				FillFromChache();
				_searchTokenSource.Cancel();
				return;
			}
			_cacheSongs.Clear();
			_ = FetchAsync(e);
		}

		private void FillFromChache()
		{
			foreach (var item in _cacheSongs)
			{
				SongEntityService.SongEntities.Add(item);
			}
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
						foreach (var (item, index) in yTs.Select((item, index) => (item, index + 1)))
						{

							SongEntityService.SongEntities.Add(item.SongEntity(index));
							_cacheSongs.Add(SongEntityService.SongEntities.Last());
						}
					App.GetService<PlayerControlViewModel>()
					.SetSongMediaButtonStatus(SongEntityService.SongEntities, Enums.StatusFindMode.ById);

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
