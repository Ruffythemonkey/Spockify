using escsoft.Interopt;
using Spockify.Helpers;
using Spockify.ViewModels;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using WinRT.Interop;

namespace Spockify.Services
{
	public class TaskbarManagerService
	{
		private readonly ConcurrentDictionary<string, IntPtr> _icons = new();
		private readonly PlayerControlViewModel player;
		private TaskbarManager _taskbarManager = null!;

	

		public TaskbarManagerService(PlayerControlViewModel player)
		{
			
			this.player = player;
			player._player.PropertyChanged += _player_PropertyChanged;
			CreateIconDict();
		}

		private void _player_PropertyChanged(object? sender, System.ComponentModel.PropertyChangedEventArgs e)
		{
			if (e.PropertyName == nameof(AppPlayer.State) && !_icons.IsEmpty)
			{

				var state = player._player.State == LibVLCSharp.Shared.VLCState.Playing ? "pause" : "play";
				_taskbarManager.UpdateButton(new ThumbnailToolbarButtonInfo
				{
					Id = 2,
					Tooltip = state,
					IconHandle = _icons[state],
					OnClick = player._player.TogglePlay
				});
			}
		}

		private void CreateIconDict()
		{
			//await ActivationService.isReady.Task;

			_icons.TryAdd("play",
			Image.SkiaIconConverter
			.CreateHIconFromStream(escsoft.Ressources.Image.ImageFromRessource.FromAssetsStream("play.png")));

			_icons.TryAdd("pause",
			Image.SkiaIconConverter
			.CreateHIconFromStream(escsoft.Ressources.Image.ImageFromRessource.FromAssetsStream("pause.png")));

			_icons.TryAdd("back",
			Image.SkiaIconConverter
			.CreateHIconFromStream(escsoft.Ressources.Image.ImageFromRessource.FromAssetsStream("back.png")));

			_icons.TryAdd("forward",
			Image.SkiaIconConverter
			.CreateHIconFromStream(escsoft.Ressources.Image.ImageFromRessource.FromAssetsStream("forward.png")));

			CreateTaskbarManager();

		}

		private void CreateTaskbarManager()
		{
			_taskbarManager = new(WindowNative.GetWindowHandle(App.MainWindow));
			CreateButtons();
		}

		private void CreateButtons()
		{
			var back = new ThumbnailToolbarButtonInfo()
			{
				Id = 1,
				Tooltip = "back",
				IconHandle = _icons["back"],
				OnClick = BackClick
			};
			var play = new ThumbnailToolbarButtonInfo()
			{
				Id = 2,
				Tooltip = "paly",
				IconHandle = _icons["play"],
				OnClick = player._player.TogglePlay
			};

			var forward = new ThumbnailToolbarButtonInfo()
			{
				Id = 3,
				Tooltip = "forward",
				IconHandle = _icons["forward"],
				OnClick = ForwardClick
			};

			_taskbarManager.AddButtons([back, play, forward]);
		}

		private void BackClick()
		{
			player.UiPreviousPlayCommand.Execute(null);
		}

		private void ForwardClick()
		{
			player.UiNextPlayCommand.Execute(null);
		}
	}
}
