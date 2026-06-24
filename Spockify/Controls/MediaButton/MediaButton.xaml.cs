using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using Spockify.Models.DBEntity;
using Spockify.ViewModels;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using System.Threading.Tasks;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Spockify.Controls.MediaButton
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
			if (d is MediaButton media && e.NewValue is bool b)
			{
				media.State = b ? MediaButtonState.Focused : media.SongSource.MediaButtonState;
			}
		}

		public SongEntity SongSource
		{
			get { return (SongEntity)GetValue(SongSourceProperty); }
			set { SetValue(SongSourceProperty, value); }
		}

		// Using a DependencyProperty as the backing store for SongSource.  This enables animation, styling, binding, etc...
		public static readonly DependencyProperty SongSourceProperty =
			DependencyProperty.Register(nameof(SongSource), typeof(SongEntity), typeof(MediaButton), new PropertyMetadata(null));


		public MediaButtonState State
		{
			get => (MediaButtonState)GetValue(StateProperty);
			set => SetValue(StateProperty, value);
		}

		public static readonly DependencyProperty StateProperty =
			DependencyProperty.Register(
				nameof(State),
				typeof(MediaButtonState),
				typeof(MediaButton),
				new PropertyMetadata(MediaButtonState.Idle));

		private MediaButtonState CalculateState()
		{
			if (SongSource?.IsBuffering == true)
				return MediaButtonState.Buffering;

			if (ParentFocus)
				return MediaButtonState.Focused;

			if (SongSource?.IsPlaying == true)
				return MediaButtonState.Playing;

			return MediaButtonState.Idle;
		}

		private void UpdateVisualState()
		{
			VisualStateManager.GoToState(
				this,
				CalculateState().ToString(),
				true);
		}

		//public static string GlyphCalculator(MediaButtonState state)
		//=> state == MediaButtonState.Playing ? "\uE769" : "\uE768";

		private async void Grid_Tapped(object sender, TappedRoutedEventArgs e)
		{
			await App.GetService<PlayerControlViewModel>().SetSource(this.SongSource);
		}

	}
}
