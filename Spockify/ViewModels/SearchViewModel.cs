using Spockify.Extensions;
using Spockify.Models;
using Spockify.Models.DBEntity;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;

namespace Spockify.ViewModels
{
	public partial class SearchViewModel() : BaseViewModel
	{

		CancellationTokenSource _searchTokenSource = new();

		public ObservableCollection<SongEntity> YTMusicRequests { get; set; } = [];

		public override void OnNavigatedTo(object? parameter)
			=> Search(parameter as string);

		private void Search(string? e)
		{
			if (e is null) return;

			if (YTMusicRequests.Count > 0)
				YTMusicRequests.Clear();

			if (string.IsNullOrWhiteSpace(e))
			{
				_searchTokenSource.Cancel();
				return;
			}
			_ = FetchAsync(e);
		}

		private async Task FetchAsync(string e)
		{
			await _searchTokenSource.CancelAsync();
			_searchTokenSource = new();
			try
			{
				var _searchEngine = new nodeprovider.Helpers.NodeProcess();
				var req = await _searchEngine.Console($"searchscriptv2.js \"{e}\"", _searchTokenSource.Token);

				var data = JsonSerializer.Deserialize<List<YTMusicRequest>>(req);

				_dispatcher.TryEnqueue(() =>
				{
					if (data is List<YTMusicRequest> yTs && yTs.Count > 0)
						foreach (var item in yTs)
						{
							YTMusicRequests.Add(item.SongEntity());
						}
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
