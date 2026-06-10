using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media.Animation;
using System;

namespace Spockify.Helpers;

public static class AnimationHelper
{
	public static void FadeIn(
		UIElement element,
		double durationMs = 300)
	{
		var animation = new DoubleAnimation
		{
			From = 0,
			To = 1,
			Duration = TimeSpan.FromMilliseconds(durationMs)
		};

		var storyboard = new Storyboard();
		storyboard.Children.Add(animation);

		Storyboard.SetTarget(animation, element);
		Storyboard.SetTargetProperty(animation, "Opacity");

		storyboard.Begin();
	}

	public static void FadeOut(
		UIElement element,
		double durationMs = 300)
	{
		var animation = new DoubleAnimation
		{
			From = 1,
			To = 0,
			Duration = TimeSpan.FromMilliseconds(durationMs)
		};

		var storyboard = new Storyboard();
		storyboard.Children.Add(animation);

		Storyboard.SetTarget(animation, element);
		Storyboard.SetTargetProperty(animation, "Opacity");

		storyboard.Begin();
	}
}