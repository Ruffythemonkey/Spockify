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
		public ObservableListSongEntity SongEntities { get; } = new();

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

				var req = await App.Analytics.AnalyticsGeneratedSongsAsync();

				_dispatcher.TryEnqueue(() =>
				{
					SongEntities.AddRange(req);
				});

			}
			catch (Exception ex)
			{
				ex.UiErrorMessage();
			}

		}
	}
}
