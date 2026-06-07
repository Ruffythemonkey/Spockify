using CommunityToolkit.Mvvm.ComponentModel;
using Spockify.Models.DBEntity;
using Spockify.Views;
using System;
using System.Collections.Generic;
using System.Text;

namespace Spockify.ViewModels
{
	public partial class PlaylistViewModel : BaseViewModel
	{
		[ObservableProperty]
		public partial Playlist SelectedPlaylist { get; set; }

		public override void OnNavigatedTo(object? parameter)
			=> SelectedPlaylist = (parameter as Playlist)!;
			
		
	}
}
