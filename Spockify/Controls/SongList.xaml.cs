using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Documents;
using Spockify.Extensions;
using Spockify.Helpers;
using Spockify.Models;
using Spockify.Models.DBEntity;
using Spockify.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text.Json;
using Windows.UI.ViewManagement.Core;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Spockify.Controls
{
	public sealed partial class SongList : UserControl
	{
		public SongList()
		{
			InitializeComponent();
		}

		private DragAndDropInstanceHelper DragAndDropHelper { get => App.GetService<DragAndDropInstanceHelper>(); }

		private SongEntityService SongEntities { get => App.GetService<SongEntityService>(); }



		public bool CompactMode
		{
			get { return (bool)GetValue(CompactModeProperty); }
			set { SetValue(CompactModeProperty, value); }
		}

		// Using a DependencyProperty as the backing store for CompactMode.  This enables animation, styling, binding, etc...
		public static readonly DependencyProperty CompactModeProperty =
			DependencyProperty.Register(nameof(CompactMode), typeof(bool), typeof(SongList), new PropertyMetadata(false));



		public bool CanReorder
		{
			get { return (bool)GetValue(CanReorderProperty); }
			set { SetValue(CanReorderProperty, value); }
		}

		// Using a DependencyProperty as the backing store for CanReorder.  This enables animation, styling, binding, etc...
		public static readonly DependencyProperty CanReorderProperty =
			DependencyProperty.Register(nameof(CanReorder), typeof(bool), typeof(SongList), new PropertyMetadata(true));

		public object Header
		{
			get { return (object)GetValue(HeaderProperty); }
			set { SetValue(HeaderProperty, value); }
		}

		// Using a DependencyProperty as the backing store for Header.  This enables animation, styling, binding, etc...
		public static readonly DependencyProperty HeaderProperty =
			DependencyProperty.Register(nameof(Header), typeof(object), typeof(SongList), new PropertyMetadata(null));



		private void SongListView_DragItemsStarting(object sender, DragItemsStartingEventArgs e)
		{
			try
			{
				if (e.Items.First() is SongEntity request)
				{
					DragAndDropHelper.ReOrderItems = false;

					// Why use request.YTMusicRequest.SongEntity()
					// creates new SongEntity, Song is completeley, not bounded an Playlist
					// Thats fixed logic bugs
					var str = JsonSerializer.Serialize(request.YTMusicRequest.SongEntity());
					e.Data.SetText(str);
				}

			}
			catch
			{
				DragAndDropHelper.ReOrderItems = true;
			}
		}

		private void SongListView_DragItemsCompleted(ListViewBase sender, DragItemsCompletedEventArgs args)
		{
			DragAndDropHelper.ReOrderItems = true;
			if (args.DropResult == Windows.ApplicationModel.DataTransfer.DataPackageOperation.Move)
			{
				_ = SongEntities.SortAsync();
			}
		}

		public static string AdditionalString(List<string> song)
		=> string.Join("", song.SkipLast(1)) ?? "";
		public static string TimeString(List<string> song)
		=> song.Last();

		public static string IndexString(SongEntity guid)
		=> App.GetService<SongEntityService>().SongEntities.IndexOf(guid).ToString();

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

	}
}

