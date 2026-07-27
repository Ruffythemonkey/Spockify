using Microsoft.UI.Xaml;
using Spockify.Interfaces;
using Spockify.ViewModels;
using System;
using System.ComponentModel;
using System.Runtime.CompilerServices;

namespace Spockify.Services
{
	public class DanceModeService : INotifyPropertyChanged
	{
		public bool IsPlaying { get; set => SetProperty(ref field, value, SwitchVisibility); }
		= false;
		public bool IsDanceModeOn { get; set => SetProperty(ref field, value, SwitchVisibility); }
		= App.Settings.DanceMode;
		public bool IsCorrectedPage { get; set => SetProperty(ref field, value, SwitchVisibility); }
		= App.GetService<NavigationService>().FrameViewModel() is ISongViewModel;
		public double Visibility { get; set => SetProperty(ref field, value); }
		= 0;

		public DanceModeService()
		{
			App.Settings.PropertyChanged += Settings_PropertyChanged;
			App.GetService<PlayerControlViewModel>()._player._mediaPlayer.Paused += (_, _) => IsPlaying = false;
			App.GetService<PlayerControlViewModel>()._player._mediaPlayer.Playing += (_, _) => IsPlaying = true;
			App.GetService<NavigationService>().OnNavigated += DanceModeService_OnNavigated;
		}

		private void DanceModeService_OnNavigated(object? sender, Microsoft.UI.Xaml.Navigation.NavigationEventArgs e)
		{
			IsCorrectedPage = App.GetService<NavigationService>().FrameViewModel() is ISongViewModel;
		}

		private void Settings_PropertyChanged(object? sender, PropertyChangedEventArgs e)
		{
			IsDanceModeOn = e.PropertyName == nameof(App.Settings.DanceMode) ? App.Settings.DanceMode : IsDanceModeOn;
		}

		public event PropertyChangedEventHandler? PropertyChanged;

		private void SwitchVisibility()
		{
			App.MainWindow.DispatcherQueue.TryEnqueue(()
			=> Visibility = IsPlaying && IsDanceModeOn && IsCorrectedPage ? 1 : 0);
		}

		private void SetProperty<T>(ref T field, T value, Action? action = null, [CallerMemberName] string propName = "")
		{
			if (!Equals(field, value))
			{
				field = value;
				action?.Invoke();
				PropertyChanged?.Invoke(this, new(propName));
			}
		}
	}
}
