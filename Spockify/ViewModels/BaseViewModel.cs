using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.UI.Dispatching;
using Spockify.Contracts.ViewModels;
using Spockify.Helpers;
using Spockify.Models.DBEntity;
using Spockify.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace Spockify.ViewModels
{
	public abstract partial class BaseViewModel : ObservableObject, INavigationAware, IDisposable
	{
		[ObservableProperty]
		public partial bool IsBussy { get; set; }


		public bool _IsDispose;

		public DispatcherQueue _dispatcher => App.MainWindow.DispatcherQueue;

		public SongEntityService SongEntityService => App.GetService<SongEntityService>();

		public PlaylistService PlaylistService => App.GetService<PlaylistService>();

		//public ObservableList<SongEntity> SongEntities { get => App.GetService<SongEntityService>().SongEntities; }

		//public ObservableCollection<Playlist> Playlists { get => App.GetService<PlaylistService>().Playlists; }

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
