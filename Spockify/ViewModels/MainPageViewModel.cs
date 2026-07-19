using escsoft.YoutubeMusic.Data;
using Spockify.Extensions;
using Spockify.Helpers;
using Spockify.Interfaces;
using Spockify.Models.DBEntity;
using Spockify.Services;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Spockify.ViewModels
{
	public partial class MainPageViewModel : BaseViewModel, ISongViewModel
	{
		private string[] Interests = { "#tekk", "#80s" };

		public ObservableListSongEntity SongEntities { get; } = new();

		//TODO: For later LazyLoading
		private Dictionary<string, YTRequestData> IntrestDict = new();

		public Playlist? _Playlist => null;

		public override void OnInitialization()
		{
			_ = FetchStartData();
			base.OnInitialization();
		}

		private async Task FetchStartData()
		{
			await ActivationService.isReady.Task;
			try
			{
				await ContentDialogs.EnviromentLoadingContentDialog
					.EnviromentLoadingDialog
					.ShowAsync();

				var nodejs = new nodeprovider.Helpers.NodeProcess();

				foreach (var item in Interests)
				{
					var req = await escsoft.YoutubeMusic.Youtubebei.FetchDataAsync(item, HttpCli());
					_dispatcher.TryEnqueue(() =>
					{
						this.IntrestDict.Add(item, req);
						if (req.YTEndpoints.Count > 0)
							SongEntities.AddRange(req.YTEndpoints);
					});
				}
			}
			catch (Exception ex)
			{
				ex.UiErrorMessage();
			}

		}
	}
}
