using Microsoft.UI.Xaml.Controls;
using Spockify.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace Spockify.Extensions
{
	public static class InfoServiceExtension
	{
		public static void CopyToInfoMessage(this InfoService info, string songTitle, string playlistName)
		=> App.MainWindow.DispatcherQueue.TryEnqueue(() =>
		{
			info.Message($"Playlist: {songTitle}",
		$"➡️ {playlistName}",
		TimeSpan.FromSeconds(3),
		InfoBarSeverity.Success);
		});
		
	}
}
