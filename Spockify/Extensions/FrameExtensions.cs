using Microsoft.UI.Xaml.Controls;
using System;
using System.Runtime.CompilerServices;

namespace Spockify.Extensions
{
    public static class FrameExtensions
    {
		public static object? GetPageViewModel(this Frame frame) 
			=> frame?.Content?.GetType().GetProperty("ViewModel")?.GetValue(frame.Content, null);

		public static string? GetPageName(this Frame frame)
			=>  frame?.Content?.GetType()?.Name;

		public static Type GetPageType(this Frame frame)
			=> frame?.Content.GetType()!;

		public static bool PageIsActive<T>(this Frame frame) where T : class
			=> frame.Content is T;
		public static bool PageIsActive(this Frame frame,string PageName)
			=> frame.Content?.GetType().Name == PageName;
	}
}
