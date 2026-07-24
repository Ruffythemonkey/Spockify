using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media.Imaging;
using Spockify.Models.DBEntity;
using Spockify.ViewModels;
using escsoft.Ressources.Image;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Spockify.Controls.MediaButton
{
	public sealed partial class MediaButton : UserControl
	{

		public BitmapImage _equlizerImage { get; set; } = ImageFromRessource.FromAssets("equilizer.gif");

		public MediaButton()
		{
			InitializeComponent();
		}

		public bool ParentFocus
		{
			get { return (bool)GetValue(ParentFocusProperty); }
			set { SetValue(ParentFocusProperty, value); }
		}

		// Using a DependencyProperty as the backing store for ParentFocus.  This enables animation, styling, binding, etc...
		public static readonly DependencyProperty ParentFocusProperty =
			DependencyProperty.Register(nameof(ParentFocus), typeof(bool), typeof(MediaButton), new PropertyMetadata(false, OnParentFocus));

		private static void OnParentFocus(DependencyObject d, DependencyPropertyChangedEventArgs e)
		{
			if (d is MediaButton media && e.NewValue is bool b)
			{
				media.State = b ? MediaButtonState.Focused : media.SongSource.MediaButtonState;
			}
		}

		public SongEntity SongSource
		{
			get { return (SongEntity)GetValue(SongSourceProperty); }
			set { SetValue(SongSourceProperty, value); }
		}

		// Using a DependencyProperty as the backing store for SongSource.  This enables animation, styling, binding, etc...
		public static readonly DependencyProperty SongSourceProperty =
			DependencyProperty.Register(nameof(SongSource), typeof(SongEntity), typeof(MediaButton), new PropertyMetadata(null));

		public bool TabbingEnable
		{
			get { return (bool)GetValue(TabbingEnableProperty); }
			set { SetValue(TabbingEnableProperty, value); }
		}

		// Using a DependencyProperty as the backing store for TabbingEnable.  This enables animation, styling, binding, etc...
		public static readonly DependencyProperty TabbingEnableProperty =
			DependencyProperty.Register(nameof(TabbingEnable), typeof(bool), typeof(MediaButton), new PropertyMetadata(true));

		public MediaButtonState State
		{
			get => (MediaButtonState)GetValue(StateProperty);
			set {
				if (ParentFocus) //Fix when cursor over SongItem
				{
					if (SongSource?.MediaButtonState == MediaButtonState.Buffering)
					{
						value = MediaButtonState.Buffering;
					}
					else
					{
						value = MediaButtonState.Focused;
					}
				}
				SetValue(StateProperty, value);
			}
		}

		public static readonly DependencyProperty StateProperty =
			DependencyProperty.Register(
				nameof(State),
				typeof(MediaButtonState),
				typeof(MediaButton),
				new PropertyMetadata(MediaButtonState.Idle));

		private async void Grid_Tapped(object sender, TappedRoutedEventArgs e)
		{
			if (TabbingEnable)
				await App.GetService<PlayerControlViewModel>().SetSourceAsync(this.SongSource);
		}

	}
}
