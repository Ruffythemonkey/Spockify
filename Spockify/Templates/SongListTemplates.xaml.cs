using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Spockify.Interfaces;
using Spockify.Models.DBEntity;
using Spockify.Services;
using Spockify.Views;
using System;
using System.Threading.Tasks;
using Spockify.Extensions;
using System.Linq;

namespace Spockify.Templates
{
	public partial class SongListTemplates
	{
		private readonly PlaylistService _playlistService;

		public SongListTemplates()
		{
			InitializeComponent();
			this._playlistService = App.GetService<PlaylistService>();
		}

		public static string ButifyDateTimeString(DateTime date)
		{
			var diff = DateTime.Now - date;

			if (diff.TotalMinutes < 1)
			{
				int s = (int)diff.TotalSeconds;
				return $"vor {s} {(s == 1 ? "Sekunde" : "Sekunden")}";
			}

			if (diff.TotalHours < 1)
			{
				int m = (int)diff.TotalMinutes;
				return $"vor {m} {(m == 1 ? "Minute" : "Minuten")}";
			}

			if (diff.TotalDays < 1)
			{
				int h = (int)diff.TotalHours;
				return $"vor {h} {(h == 1 ? "Stunde" : "Stunden")}";
			}

			if (diff.TotalDays < 30)
			{
				int d = (int)diff.TotalDays;
				return $"vor {d} {(d == 1 ? "Tag" : "Tagen")}";
			}

			return $"am {date:dd.MM.yyyy}";
		}

		private void Hyperlink_Click(Microsoft.UI.Xaml.Documents.Hyperlink sender, Microsoft.UI.Xaml.Documents.HyperlinkClickEventArgs args)
		{
			if (Helpers.XDataHelper.GetXData(sender) is SongEntity entity)
			{
				App.GetService<NavigationService>().Navigate<SearchPage>(entity.Artist);
			}
		}

		private void MenuFlyout_Opening(object sender, object e)
		{
			if (sender is MenuFlyout menuFlyout)
			{
				if (menuFlyout.Items.FirstOrDefault(x => (x.Tag is string s) && s == "MenuPlaylist")
				is MenuFlyoutSubItem item)
				{
					item.IsEnabled = menuFlyout.Target.DataContext != null;
					if (!item.IsEnabled)
					{
						return;
					}

					item.Items.Clear();
					if (menuFlyout.Target.DataContext is SongEntity song)
					{
						var cache = song;
						item.CreatePlaylistItems(cache);
					}
				}
			}
		}

		private async Task RemoveSong(SongEntity data)
		{
			await _playlistService.DeleteSongAsync(data);
			if (App.GetService<NavigationService>().FrameViewModel() is ISongViewModel songView)
			{
				DispatcherQueue.TryEnqueue(() => songView.SongEntities.Remove(data));
			}
		}

		private void RemoveMenuFlyoutItem_Click(object sender, RoutedEventArgs e)
		{
			if (sender is FrameworkElement fe && fe.DataContext is SongEntity song)
			{
				_ = RemoveSong(song);
			}
		}

		private void PlayerButton_Click(object sender, RoutedEventArgs e)
		{
			if (sender is Button button && button.DataContext is SongEntity entity)
			{
				App.GetService<SongListManagerService>().MediaButtonExchange(entity);
			}
		}
    }

	public class SongListDataTemplateSelcetor : DataTemplateSelector
	{
		public bool IsCompact { get; set; }
		public DataTemplate Playlist { get; set; } = null!;
		public DataTemplate Search { get; set; } = null!;
		protected override DataTemplate SelectTemplateCore(object item)
				=> IsCompact ? Search : Playlist;

	}
}
