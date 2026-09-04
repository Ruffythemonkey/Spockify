using CommunityToolkit.WinUI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Spockify.Enums;
using Spockify.Models.DBEntity;
using Spockify.Services;
using System;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Spockify.Controls.MediaButton
{
	public sealed partial class MediaButton : UserControl
	{
		private UIElement? _parentItem;

		private bool _isFocused;

		public MediaButton()
		{
			InitializeComponent();
			this.Loaded += MediaButton_Loaded;
			this.Unloaded += MediaButton_Unloaded;
		}

		private void MediaButton_Loaded(object sender, RoutedEventArgs e)
		{
			// Falls bereits registriert (z.B. bei Container-Recycling), zuerst sauber abmelden
			UnsubscribeFromParent();

			if (this.Parent is UIElement parent
				&& parent.FindAscendant<SelectorItem>() is UIElement selector)
			{
				_parentItem = selector;
				selector.PointerEntered += Selector_PointerEntered;
				selector.PointerExited += Selector_PointerExited;
			}
		}

		private void MediaButton_Unloaded(object sender, RoutedEventArgs e)
		{
			UnsubscribeFromParent();
		}

		private void UnsubscribeFromParent()
		{
			if (_parentItem is not null)
			{
				_parentItem.PointerEntered -= Selector_PointerEntered;
				_parentItem.PointerExited -= Selector_PointerExited;
				_parentItem = null;
			}
		}

		private void Selector_PointerEntered(object sender, Microsoft.UI.Xaml.Input.PointerRoutedEventArgs e)
		{
			_isFocused = true;
			MediaStateChange();
		}

		private void Selector_PointerExited(object sender, Microsoft.UI.Xaml.Input.PointerRoutedEventArgs e)
		{
			_isFocused = false;
			MediaStateChange();
		}

		public MediaButtonState State
		{
			get { return (MediaButtonState)GetValue(StateProperty); }
			set { SetValue(StateProperty, value); }
		}

		// Using a DependencyProperty as the backing store for State. This enables animation, styling, binding, etc...
		public static readonly DependencyProperty StateProperty =
			DependencyProperty.Register(nameof(State), typeof(MediaButtonState), typeof(MediaButton), new PropertyMetadata(MediaButtonState.Idle));

		public SongEntity SongSource
		{
			get { return (SongEntity)GetValue(SongSourceProperty); }
			set { SetValue(SongSourceProperty, value); }
		}

		// Using a DependencyProperty as the backing store for SongSource. This enables animation, styling, binding, etc...
		public static readonly DependencyProperty SongSourceProperty =
			DependencyProperty.Register(nameof(SongSource), typeof(SongEntity), typeof(MediaButton), new PropertyMetadata(null));

		public SongEntityState SongEntityState
		{
			get { return (SongEntityState)GetValue(SongEntityStateProperty); }
			set { SetValue(SongEntityStateProperty, value); }
		}

		// Using a DependencyProperty as the backing store for SongEntityState. This enables animation, styling, binding, etc...
		public static readonly DependencyProperty SongEntityStateProperty =
			DependencyProperty.Register(nameof(SongEntityState), typeof(SongEntityState), typeof(MediaButton), new PropertyMetadata(SongEntityState.Idle, OnSongEntityStateChanged));

		private static void OnSongEntityStateChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			if (d is MediaButton button)
			{
				button.MediaStateChange();
			}
		}



		public bool ShowNumbers
		{
			get { return (bool)GetValue(ShowNumbersProperty); }
			set { SetValue(ShowNumbersProperty, value); }
		}

		// Using a DependencyProperty as the backing store for ShowNumbers.  This enables animation, styling, binding, etc...
		public static readonly DependencyProperty ShowNumbersProperty =
			DependencyProperty.Register(nameof(ShowNumbers), typeof(bool), typeof(MediaButton), new PropertyMetadata(true));



		private void MediaStateChange()
		{
			State = SongEntityState switch
			{
				SongEntityState.Buffering => MediaButtonState.Buffering,
				SongEntityState.Idle => _isFocused ? MediaButtonState.Focused
				: ShowNumbers ?
				MediaButtonState.Idle
				: MediaButtonState.Focused,

				SongEntityState.Playing => _isFocused ? MediaButtonState.Focused
				: ShowNumbers ?
				MediaButtonState.Playing
				: MediaButtonState.Focused,
				_ => throw new ArgumentOutOfRangeException(nameof(SongEntityState), SongEntityState, "Unknow SongEntityState-Value")
			};
		}

		private void Button_Click(object sender, RoutedEventArgs e)
		{
			App.GetService<SongListManagerService>().MediaButtonExchange(this.SongSource);
		}
	}
}