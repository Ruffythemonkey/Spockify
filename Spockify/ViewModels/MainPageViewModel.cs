using Spockify.Extensions;
using Spockify.Helpers;
using Spockify.Interfaces;
using Spockify.Models;
using Spockify.Models.DBEntity;
using Spockify.Services;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Spockify.ViewModels
{
	public partial class MainPageViewModel : BaseViewModel, ISongViewModel
	{
		private string[] Interests = { "#tekk", "#80s" };

		public ObservableListSongEntity SongEntities = new();

		public ICollection<SongEntity> _SongEntities => SongEntities;

		public Playlist? _Playlist => null;

		public override void OnInitialization()
		{
			_ = FetchStartData();
			base.OnInitialization();
		}

		private async Task FetchStartData()
		{
			await ActivationService.isReady.Task;
			await ContentDialogs.EnviromentLoadingContentDialog
			.EnviromentLoadingDialog
			.ShowAsync();

			var nodejs = new nodeprovider.Helpers.NodeProcess();

			foreach (var item in Interests)
			{
				var req = await nodejs.Console($"searchscriptv2.js \"{item}\"");
				var data = JsonSerializer.Deserialize<List<YTMusicRequest>>(req);

				_dispatcher.TryEnqueue(() =>
				{
					if (data is List<YTMusicRequest> requests)
						SongEntities.AddRange(requests);
				});


			}
		}
	}
}
