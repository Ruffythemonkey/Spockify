using CommunityToolkit.WinUI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using Spockify.Models;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;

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

		public ObservableCollection<YTMusicRequest> ItemsSource
		{
			get { return (ObservableCollection<YTMusicRequest>)GetValue(ItemsSourceProperty); }
			set { SetValue(ItemsSourceProperty, value); }
		}

		// Using a DependencyProperty as the backing store for ItemsSource.  This enables animation, styling, binding, etc...
		public static readonly DependencyProperty ItemsSourceProperty =
			DependencyProperty.Register(nameof(ItemsSource), typeof(ObservableCollection<YTMusicRequest>), typeof(SongList), new PropertyMetadata(null));

		private void SongListView_ContainerContentChanging(ListViewBase sender, ContainerContentChangingEventArgs args)
		{	
			if (args.ItemContainer.ContentTemplateRoot is FrameworkElement root &&
			root.FindName("IndexTextBlock") is TextBlock block)
			{
				var idx = sender.IndexFromContainer(args.ItemContainer);
				if (idx > -1)
					block.Text = $"{(idx + 1).ToString()}.";
			}
		}
	}
}
