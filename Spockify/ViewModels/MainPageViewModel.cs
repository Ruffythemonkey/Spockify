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

		private readonly string[] Interests = FishRandomTags();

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


				var req = await App.Analytics.AnalyticsGeneratedSongsAsync();
				//var req = await escsoft.YoutubeMusic.Youtubebei.FetchDataAsync(item, HttpCli());
				_dispatcher.TryEnqueue(() =>
				{
					//this.IntrestDict.Add(item, req);
					SongEntities.AddRange(req);
				});

			}
			catch (Exception ex)
			{
				ex.UiErrorMessage();
			}

		}

		private static string[] FishRandomTags()
		{
			var tags = App.Settings.Tags;

			if (tags.Count <= 2)
				return tags.ToArray();

			List<string> result = new(2);

			while (result.Count < 2)
			{
				string tag = tags[Random.Shared.Next(tags.Count)];

				if (!result.Contains(tag))
					result.Add(tag);
			}

			return result.ToArray();
		}
	}
}
