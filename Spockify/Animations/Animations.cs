using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media.Animation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Spockify.Animations
{
	public static class Animations
	{
		public static void OpacityFade(double to, DependencyObject? dpObject, TimeSpan? span = null)
		{
			if (dpObject == null)
				return;

			var storyboard = new Storyboard();

			var animation = new DoubleAnimation
			{
				To = to,
				Duration = span ?? TimeSpan.FromMilliseconds(150)
			};


			Storyboard.SetTarget(animation, dpObject);
			Storyboard.SetTargetProperty(animation, "Opacity");

			storyboard.Children.Add(animation);
			storyboard.Begin();
		}
	}
}
