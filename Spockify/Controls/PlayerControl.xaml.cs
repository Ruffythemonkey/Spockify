using CommunityToolkit.WinUI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.UI.Xaml.Navigation;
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
	public sealed partial class PlayerControl : UserControl
	{

		private Thumb? TrackThumb { get; set; }
		public PlayerControl()
		{
			InitializeComponent();
			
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
