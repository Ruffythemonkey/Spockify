using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.WinUI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Input;
using Spockify.Models.DBEntity;
using Spockify.Services;
using Spockify.ViewModels;
using Spockify.Views;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Spockify.Controls
{
	public sealed partial class VolumeControl : UserControl
	{

		private SongListManagerService _songManager = App.GetService<SongListManagerService>();
		private Thumb? TrackThumb { get; set; }

		[RelayCommand]
		public void NavigateRadioStation() => App.NavigationService.Navigate<RadioPage>();

		[RelayCommand]
		private void RadioItemClick(SongEntity entity)
		{
			_songManager.RadioButtonExcange(entity);
		}

		private MenuFlyoutItem AddRadioSender = null!;

		public PlayerControlViewModel ViewModel { get; }

		public VolumeControl()
		{
			ViewModel = App.GetService<PlayerControlViewModel>();
			InitializeComponent();
			CreateCBControls();
		}

		private void CreateCBControls()
		{
			AddRadioSender = new MenuFlyoutItem
			{
				Text = "RadioSenderAdd".GetLocalized(),
				Icon = new FontIcon { Glyph = "\uE710" },
				Command = NavigateRadioStationCommand,
			};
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
			((FrameworkElement)VolumeSlider).FindDescendant("HorizontalTrackRect")?.Visibility = Visibility.Collapsed;
		}

		private void VolumeSlider_ManipulationCompleted(object sender, ManipulationCompletedRoutedEventArgs e)
		{
			App.Settings.Volume = (int)VolumeSlider.Value;
		}

		private void MenuFlyout_Opening(object sender, object e)
		{
			if (sender is MenuFlyout flyout && flyout.Items.Count == 0)
			{
				var selectd = ViewModel._player._mediaPlayer.OutputDevice;
				var devices = ViewModel._player._mediaPlayer.AudioOutputDeviceEnum;//vLC.AudioOutputs;

				foreach (var item in devices)
				{
					flyout.Items.Add(new RadioMenuFlyoutItem()
					{
						Text = item.Description,
						IsChecked = selectd == null && item.DeviceIdentifier == "" ? true : selectd == item.DeviceIdentifier,
						Command = ViewModel.SetAudioDeviceCommand,
						CommandParameter = item
					});
				}

			}
		}

		private void JumplistButton_Click(object sender, RoutedEventArgs e)
		{
			if (ViewModel.SongListManager.SelectedEntity is SongEntity)
			{
				PreviewTechingTip.IsOpen = true;
			}
		}

		private async void RadioSenderMenu_Opening(object sender, object e)
		{
			RadioSenderMenu.Items.Clear();
			var _radioService = App.GetService<RadioDataService>();

			foreach (var item in _radioService.RadioStations)
			{
				await DispatcherQueue.EnqueueAsync(() => AddRadioStationRadioMenuItem(item));

			}

			if (_radioService.RadioStations.Count > 0)
			{
				RadioSenderMenu.Items.Add(new MenuFlyoutSeparator());
			}
			RadioSenderMenu.Items.Add(AddRadioSender);

		}

		private void AddRadioStationRadioMenuItem(SongEntity station)
		{
			var item = CreateFromSongEntity(station);
			RadioSenderMenu.Items.Add(item);
			item.IsChecked = Equals(_songManager.SelectedEntity.VideoId, station.VideoId);
		}

		private RadioMenuFlyoutItem CreateFromSongEntity(SongEntity entity)
		{
			return new RadioMenuFlyoutItem()
			{
				Text = entity.Title,
				DataContext = entity,
				Command = RadioItemClickCommand,
				CommandParameter = entity
			};
		}
	}
}
