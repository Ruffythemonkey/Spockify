using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using Spockify.Contracts.ViewModels;
using Spockify.Extensions;
using Spockify.Views;
using System;
using System.Collections.Generic;

namespace Spockify.Services
{
	public class NavigationService
	{
		private Frame _frame = null!;

		public event EventHandler<NavigationEventArgs>? OnNavigated;

		//Here must all Pages Registerd
		private Dictionary<string, Type> _pages = new()
		{
			{nameof(SearchPage),typeof(SearchPage)},
			{nameof(OptionsPage),typeof(OptionsPage)},
			{nameof(PlaylistPage),typeof(PlaylistPage)},
			{nameof(MainPage),typeof(MainPage)},
			{nameof(RadioPage),typeof(RadioPage)},
		};

		public NavigationService()
		{
			if (_pages.Count == 0)
			{
				throw new Exception("_pages must be set");
			}
		}

		public bool CanGoBack => _frame?.CanGoBack ?? false;

		public void SetMainFrame(Frame frame)
		{
			if (_frame != null)
			{
				_frame.Navigated -= (s, e) => OnNavigated?.Invoke(s, e);
				_frame.Content = null;
			}
			_frame = frame;
			_frame?.Navigated += (s, e) => OnNavigated?.Invoke(s, e);
		}

		public void GoBack()
		{
			if (CanGoBack)
			{
				_frame?.GoBack();
			}
		}

		public bool FrameType<T>() => _frame.Content is T;

		public object? FrameViewModel() => _frame.GetPageViewModel();


		private void Navigate(string pageName, object? parameter = null)
		{
			if (!_pages.TryGetValue(pageName, out var type))
				throw new KeyNotFoundException("Page must be registert");

			if (_frame == null)
				throw new InvalidOperationException("no frame field, please use init first");

			Helpers.AnimationHelper.FadeOut(_frame);
			//Animations.Animations.OpacityFade(0, _frame, TimeSpan.FromMilliseconds(300));
			if (!_frame.PageIsActive(pageName))
			{
				_frame.Navigate(type);
				//_frame.BackStack.Clear();
			}
			//Animations.Animations.OpacityFade(1, _frame, TimeSpan.FromMilliseconds(300));
			Helpers.AnimationHelper.FadeIn(_frame);

			if (_frame.GetPageViewModel() is INavigationAware aware)
			{
				aware.OnNavigatedTo(parameter);
			}
		}

		public void Navigate<T>(object? parameter = null) where T : Page
			=> Navigate(typeof(T).Name, parameter);
	}
}
