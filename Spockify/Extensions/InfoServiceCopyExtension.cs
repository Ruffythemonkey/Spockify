using CommunityToolkit.WinUI;
using Microsoft.UI.Xaml.Controls;
using Spockify.Models.DBEntity;
using Spockify.Services;
using System;
using System.Threading.Tasks;


namespace Spockify.Extensions
{
	public static class InfoServiceCopyExtension
	{

		public static event EventHandler<Playlist>? CopyToExchahged;
		private static void CopyToInfoMessage(this InfoService info, string songTitle, string playlistName)
		{
			App.MainWindow.DispatcherQueue.TryEnqueue(() =>
				{
					info.Message($"Playlist: {songTitle}",
				$"➡️ {playlistName}",
				TimeSpan.FromSeconds(3),
				InfoBarSeverity.Success);
				});
		}

		private static void CopyToInfoFailMessage(this InfoService info, string songTitle, string playlistName)
			=> App.MainWindow.DispatcherQueue.TryEnqueue(() =>
			{
				info.Message("Copy Faild",
			string.Format("CopyTo".GetLocalized()!, [songTitle, playlistName]),
			TimeSpan.FromSeconds(3),
			InfoBarSeverity.Warning);
			});

		public static async Task<bool> CopyTo(SongEntity entity, Playlist playlist)
		{
			bool IsCopy = await App.GetService<PlaylistService>().AddSong(playlist, entity);

			if (IsCopy)
			{
				App.AppInfo.CopyToInfoMessage(entity.Title, playlist.Name);
				CopyToExchahged?.Invoke(null, playlist);
			}
			else
				App.AppInfo.CopyToInfoFailMessage(entity.Title, playlist.Name);

			return IsCopy;
		}
	}
}
