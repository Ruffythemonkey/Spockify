using CommunityToolkit.Mvvm.Input;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Spockify.Interfaces;
using Spockify.Models.DBEntity;
using Spockify.Services;
using Spockify.Views;
using System;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Spockify.Templates
{
	public partial class SongListTemplates
	{
		private readonly PlaylistService _playlistService;

		public IAsyncRelayCommand<(Playlist playlist, SongEntity song)> AddPlaylistCommand { get; }


		public SongListTemplates()
		{
			InitializeComponent();
			AddPlaylistCommand = new AsyncRelayCommand<(Playlist playlist, SongEntity song)>(AddPlaylist);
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
			if (sender is MenuFlyout menuFlyout
			&& menuFlyout.Target is FrameworkElement fe
			&& fe.DataContext is SongEntity entity)
			{
				var menuPlaylist = menuFlyout.Items
				.FirstOrDefault(x => (x.Tag is string s) && s == "MenuPlaylist");
				
				if (menuPlaylist is MenuFlyoutSubItem submenu)
				{

					submenu.Items.Clear();
					var playlists = _playlistService.Playlists;

					foreach (var item in playlists)
					{
						if (item.Id == entity.PlaylistId)
						{
							continue;
						}

						var m = new MenuFlyoutItem()
						{
							Text = item.Name,
							Command = AddPlaylistCommand,
							CommandParameter = (item, entity)
						};
						submenu.Items.Add(m);
					}

					submenu.IsEnabled = submenu.Items.Count > 0;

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
		private async Task AddPlaylist((Playlist playlist, SongEntity song) data)
		{
			await _playlistService.AddSong(data.playlist, data.song);
		}

		private void RemoveMenuFlyoutItem_Click(object sender, RoutedEventArgs e)
		{
			if (sender is FrameworkElement fe && fe.DataContext is SongEntity song)
			{
				_ = RemoveSong(song);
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
