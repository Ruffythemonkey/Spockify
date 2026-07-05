using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Animation;
using Microsoft.UI.Xaml.Navigation;
using Spockify.Contracts.ViewModels;
using Spockify.Extensions;
using Spockify.Interfaces;
using Spockify.Views;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Spockify.Services
{
	public class NavigationService
	{
		private Frame _frame = null!;

		private NavigationView _view = null!;

		public event EventHandler<NavigationEventArgs>? OnNavigated;

		//Here must all Pages Registerd
		private Dictionary<string, Type> _pages = new()
		{
			{nameof(SearchPage),typeof(SearchPage)},
			{nameof(OptionsPage),typeof(OptionsPage)},
			{nameof(PlaylistPage),typeof(PlaylistPage)},
			{nameof(MainPage),typeof(MainPage)},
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
			=> _frame = frame;

		public void GoBack()
		{
			if (CanGoBack)
			{
				_frame?.GoBack();
			}
		}

		public object? FrameViewModel() => _frame.GetPageViewModel();

		public NavigationViewItem? GetViewItem(Type type)
		{
			return GetSelectedItem(_view.MenuItems, type)
				?? GetSelectedItem(_view.FooterMenuItems, type);
		}

		private NavigationViewItem? GetSelectedItem(IEnumerable<object> menuItems, Type pageType)
		{

			foreach (var item in menuItems.OfType<NavigationViewItem>())
			{
				if (IsMenuItemForPageType(item, pageType))
				{
					return item;
				}

				var selectedChild = GetSelectedItem(item.MenuItems, pageType);
				if (selectedChild != null)
				{
					return selectedChild;
				}
			}

			return null;
		}

		private bool IsMenuItemForPageType(NavigationViewItem menuItem, Type sourcePageType)
		{
			if (menuItem.Tag is string pageKey)
			{
				return _pages.TryGetValue(pageKey, out var type) && type == sourcePageType;
			}

			return false;
		}

		public void Init(Frame frame, NavigationView navigationView)
		{
			if (_frame is null)
			{
				_frame = frame;
				_view = navigationView;
				_view.ItemInvoked += _view_ItemInvoked;
				_frame.Navigated += _frame_Navigated;
			}
		}

		private void _frame_Navigated(object sender, NavigationEventArgs e)
		{
			OnNavigated?.Invoke(sender, e);
		}

		private void _view_ItemInvoked(NavigationView sender, NavigationViewItemInvokedEventArgs args)
		{
			if (args.InvokedItemContainer is NavigationViewItem item
				&& item.Tag is string str)
			{
				if (_frame.GetPageName() == str)
				{
					return;
				}
				Navigate(str);
			}
		}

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
				_frame.BackStack.Clear();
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
