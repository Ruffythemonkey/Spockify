using CommunityToolkit.WinUI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Data;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Navigation;
using Spockify.ViewModels;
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
	public sealed partial class VolumeControl : UserControl
	{

		private Thumb? TrackThumb { get; set; }
		public PlayerControlViewModel ViewModel { get; }
		public VolumeControl()
		{
			ViewModel = App.GetService<PlayerControlViewModel>();
			InitializeComponent();
		}

		public static string VolumeIconByDouble(double value)
		{
			return value switch
			{
				> 80 => "\uE995",
				> 49 => "\uE994",
				> 24 => "\uE993",
				> 0 => "\uE993",
				_ => "\uE74F"
			};
		}

		private void VolumeSlider_PointerEntered(object sender, PointerRoutedEventArgs e)
		{
			Animations.Animations.OpacityFade(1, TrackThumb);
		}

		private void VolumeSlider_PointerExited(object sender, PointerRoutedEventArgs e)
		{
			Animations.Animations.OpacityFade(0, TrackThumb);
		}

		private void VolumeSlider_Loaded(object sender, RoutedEventArgs e)
		{
			TrackThumb = ((FrameworkElement)VolumeSlider).FindDescendant<Thumb>();
			TrackThumb?.Opacity = 0;

			//hide TackSlider Track
			//((FrameworkElement)VolumeSlider).FindDescendant("HorizontalTrackRect")?.Visibility = Visibility.Collapsed;
		}
	}
}
