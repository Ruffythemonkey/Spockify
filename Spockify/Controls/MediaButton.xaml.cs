using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using Spockify.Models.DBEntity;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Spockify.Controls
{
	public sealed partial class MediaButton : UserControl
	{
		public MediaButton()
		{
			InitializeComponent();
		}



		public bool ParentFocus
		{
			get { return (bool)GetValue(ParentFocusProperty); }
			set { SetValue(ParentFocusProperty, value); }
		}

		// Using a DependencyProperty as the backing store for ParentFocus.  This enables animation, styling, binding, etc...
		public static readonly DependencyProperty ParentFocusProperty =
			DependencyProperty.Register(nameof(ParentFocus), typeof(bool), typeof(MediaButton), new PropertyMetadata(false, OnParentFocus));

		private static void OnParentFocus(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			if (d is MediaButton mediaButton && e.NewValue is bool b)
			{
				mediaButton.OnParentFocusChanged(b);
			}
		}

		private void OnParentFocusChanged(bool parentFocus)
		{
			if (SongSource.IsBuffering)
			{
				TextIndex.Visibility = Visibility.Collapsed;
				ImageEquilizer.Visibility = Visibility.Collapsed;
				GlyphMediaStatus.Visibility = Visibility.Collapsed;
				return;
			}
			if (parentFocus)
				TrueFocus();
			else
				FalseFocus();
		}

		private void FalseFocus()
		{
			if (SongSource.IsPlaying)
			{
				TextIndex.Visibility = Visibility.Collapsed;
				ImageEquilizer.Visibility = Visibility.Visible;
				GlyphMediaStatus.Visibility = Visibility.Collapsed;
			}
			else
			{
				TextIndex.Visibility = Visibility.Visible;
				ImageEquilizer.Visibility = Visibility.Collapsed;
				GlyphMediaStatus.Visibility = Visibility.Collapsed;
			}
		}

		private void TrueFocus()
		{
			TextIndex.Visibility = Visibility.Collapsed;
			ImageEquilizer.Visibility = Visibility.Collapsed;
			GlyphMediaStatus.Visibility = Visibility.Visible;
		}

		public SongEntity SongSource
		{
			get { return (SongEntity)GetValue(SongSourceProperty); }
			set { SetValue(SongSourceProperty, value); }
		}

		// Using a DependencyProperty as the backing store for SongSource.  This enables animation, styling, binding, etc...
		public static readonly DependencyProperty SongSourceProperty =
			DependencyProperty.Register(nameof(SongSource), typeof(SongEntity), typeof(MediaButton), new PropertyMetadata(null, OnSongSourceChange));

		private static void OnSongSourceChange(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			if (d is MediaButton mediaButton && e.NewValue is SongEntity entity)
			{
				entity.PropertyChanged += mediaButton.Entity_PropertyChanged;
			}
		}

		private void Entity_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
		{
			if (e.PropertyName == nameof(SongSource.IsBuffering))
			{
				OnParentFocusChanged(ParentFocus);
			}
		}

		public static string GlypMediaStatus(SongEntity entity)
		=> entity.IsPlaying ? "\uE769" : "\uE768";


	}
}
