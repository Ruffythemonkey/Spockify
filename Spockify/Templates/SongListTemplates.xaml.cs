using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Spockify.Models.DBEntity;
using Spockify.Services;
using Spockify.ViewModels;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Spockify.Templates
{
	public partial class SongListTemplates
	{

		public SongListTemplates()
		{
			InitializeComponent();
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

		public static string IntToString(int i)
		=> i.ToString();

		private void PlayIcon_Tapped(object sender, Microsoft.UI.Xaml.Input.TappedRoutedEventArgs e)
		{
			if (sender is FrameworkElement fe && fe.DataContext is SongEntity entity)
			{
				_ = App.GetService<PlayerControlViewModel>().SetSource(entity);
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
