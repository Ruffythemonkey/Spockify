using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.UI.Dispatching;
using Spockify.Contracts.ViewModels;
using Spockify.Models;
using Spockify.Services;
using System;
using System.Collections.Generic;

namespace Spockify.ViewModels
{
	public abstract partial class BaseViewModel : ObservableObject, INavigationAware, IDisposable
	{
		[ObservableProperty]
		public partial bool IsBussy { get; set; }

		public AppSettings Data { get; } = App.Settings;

		public bool _IsDispose;

		public DispatcherQueue _dispatcher => App.MainWindow.DispatcherQueue;

		public SongEntityService SongEntityService => App.GetService<SongEntityService>();

		public PlaylistService PlaylistService => App.GetService<PlaylistService>();

		public SongListManagerService SongListManager => App.GetService<SongListManagerService>();

		protected BaseViewModel()
		{
			OnInitialization();
		}

		public virtual void Dispose() { }

		public virtual void OnNavigatedTo(object? parameter) { }

		public virtual void OnInitialization() { }

		public void SetProperty<T>(ref T field, T value, Action? action)
		{
			if (!EqualityComparer<T>.Default.Equals(field, value))
			{
				field = value;
				action?.Invoke();
			}
		}

	}
}
