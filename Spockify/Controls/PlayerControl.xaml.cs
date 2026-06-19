using CommunityToolkit.WinUI;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.UI.Xaml.Navigation;
using Spockify.ViewModels;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Foundation;
using Windows.Foundation.Collections;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Spockify.Controls
{
	public sealed partial class PlayerControl : UserControl
	{

		public PlayerControlViewModel ViewModel { get; }
		
		private Thumb? TrackThumb { get; set; }

		private DispatcherQueueTimer _postionTimer;

		private bool _isDragging;

		public PlayerControl()
		{
			ViewModel = App.GetService<PlayerControlViewModel>();
			InitializeComponent();
			_postionTimer = DispatcherQueue.CreateTimer();
			_postionTimer.Interval = TimeSpan.FromMilliseconds(250);
			_postionTimer.Tick += _postionTimer_Tick;
			_postionTimer.Start();
			TrackSlider.PointerEntered += TrackSlider_PointerEntered;
			TrackSlider.PointerExited += TrackSlider_PointerExited;

		}

		private void _postionTimer_Tick(DispatcherQueueTimer sender, object args)
		{
			if (_isDragging || ViewModel._mediaPlayer == null) 
			return;

			var session = ViewModel._mediaPlayer.PlaybackSession;

			if (session.NaturalDuration.TotalSeconds > 0)
			{
				//TrackSlider.Maximum = session.NaturalDuration.TotalSeconds;
				TrackSlider.Value = session.Position.TotalSeconds;
			}
		}

		private void TrackSlider_Loaded(object sender, RoutedEventArgs e)
		{
			TrackThumb = ((FrameworkElement)TrackSlider).FindDescendant<Thumb>();
			TrackThumb?.Opacity = 0;
		}

		private void TrackSlider_PointerEntered(object sender, PointerRoutedEventArgs e)
		{
			FadeThumb(1);
		}

		private void TrackSlider_PointerExited(object sender, PointerRoutedEventArgs e)
		{
			FadeThumb(0);
		}

		private void FadeThumb(double to)
		{
			if (TrackThumb == null)
				return;

			var storyboard = new Storyboard();

			var animation = new DoubleAnimation
			{
				To = to,
				Duration = TimeSpan.FromMilliseconds(150)
			};

			Storyboard.SetTarget(animation, TrackThumb);
			Storyboard.SetTargetProperty(animation, "Opacity");

			storyboard.Children.Add(animation);
			storyboard.Begin();
		}



	}
}
