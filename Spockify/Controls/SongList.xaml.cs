using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Spockify.Helpers;
using Spockify.Models;
using Spockify.Models.DBEntity;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text.Json;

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


		public List<SongEntity> SongEntities
		{
			get { return (List<SongEntity>)GetValue(SongEntitiesProperty); }
			set {
				if (value.Count > 0)
				{
					ItemsSource.Clear();
					foreach (var item in value)
					{
						ItemsSource.Add(item.YTMusicRequest);
					}
				}
				SetValue(SongEntitiesProperty, value);
			}
		}

		// Using a DependencyProperty as the backing store for MyProperty.  This enables animation, styling, binding, etc...
		public static readonly DependencyProperty SongEntitiesProperty =
			DependencyProperty.Register(nameof(SongEntities), typeof(List<SongEntity>), typeof(SongList), new PropertyMetadata(0));





		public ObservableCollection<YTMusicRequest> ItemsSource
		{
			get { return (ObservableCollection<YTMusicRequest>)GetValue(ItemsSourceProperty); }
			set { SetValue(ItemsSourceProperty, value); }
		}

		// Using a DependencyProperty as the backing store for ItemsSource.  This enables animation, styling, binding, etc...
		public static readonly DependencyProperty ItemsSourceProperty =
			DependencyProperty.Register(nameof(ItemsSource), typeof(ObservableCollection<YTMusicRequest>), typeof(SongList), new PropertyMetadata(null));

		// Change Number TextBlock 
		private void SongListView_ContainerContentChanging(ListViewBase sender, ContainerContentChangingEventArgs args)
		{
			if (args.ItemContainer.ContentTemplateRoot is FrameworkElement root &&
			root.FindName("IndexTextBlock") is TextBlock block)
			{
				var idx = sender.IndexFromContainer(args.ItemContainer);
				if (idx > -1)
					block.Text = (idx + 1).ToString();
			}
		}

		private void SongListView_DragItemsStarting(object sender, DragItemsStartingEventArgs e)
		{
			try
			{
				if (e.Items.First() is YTMusicRequest request)
				{
					DragAndDropHelper.ReOrderItems = false;
					var str = JsonSerializer.Serialize(request);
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
		}
	}
}

