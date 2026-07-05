using CommunityToolkit.WinUI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Input;
using Spockify.ViewModels;
using System;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Spockify.Controls
{
	public sealed partial class PlayerControl : UserControl
	{

		public PlayerControlViewModel ViewModel { get; }
		
		private Thumb? TrackThumb { get; set; }

		private DispatcherTimer UpdateTimer;

		private bool _isSeeking;

		public PlayerControl()
		{
			ViewModel = App.GetService<PlayerControlViewModel>();
			InitializeComponent();

			TrackSlider.PointerEntered += TrackSlider_PointerEntered;
			TrackSlider.PointerExited += TrackSlider_PointerExited;

			UpdateTimer = new(){ Interval=TimeSpan.FromMilliseconds(250)};
			UpdateTimer.Tick += UpdateTimer_Tick;
			UpdateTimer.Start();
		}

		private void UpdateTimer_Tick(object? sender, object e)
		{
			if (!_isSeeking)
			{
				TrackSlider.Value = ViewModel._player.Postion.TotalSeconds;
			}
		}

		private void TrackSlider_Loaded(object sender, RoutedEventArgs e)
		{
			TrackThumb = ((FrameworkElement)TrackSlider).FindDescendant<Thumb>();
			TrackThumb?.Opacity = 0;

			//hide TackSlider Track
			((FrameworkElement)TrackSlider).FindDescendant("HorizontalTrackRect")?.Visibility = Visibility.Collapsed;
		}

		private void TrackSlider_PointerEntered(object sender, PointerRoutedEventArgs e)
		{
			Animations.Animations.OpacityFade(1, TrackThumb);
		}

		private void TrackSlider_PointerExited(object sender, PointerRoutedEventArgs e)
		{
			Animations.Animations.OpacityFade(0, TrackThumb);
		}



		private void TrackSlider_ManipulationStarted(object sender, ManipulationStartedRoutedEventArgs e)
		{			
			_isSeeking = true;
		}

		private void TrackSlider_ManipulationCompleted(object sender, ManipulationCompletedRoutedEventArgs e)
		{
			ViewModel._player.SetMediaPostion(TimeSpan.FromSeconds(TrackSlider.Value));
			_isSeeking = false;
		}

	}
}
