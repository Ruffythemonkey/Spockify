using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System;
using System.Collections.Generic;
using System.Text;

namespace Spockify.Services
{
	public class InfoService
	{
		private InfoBar? _infoB;

		private DispatcherTimer _timer = new();

		public InfoService()
		{
			_timer.Tick += _timer_Tick;
		}

		private void _timer_Tick(object? sender, object e)
		{
			_timer.Stop();
			_infoB?.IsOpen = false;
		}

		public void Message(string Title, string Message, InfoBarSeverity severity = InfoBarSeverity.Informational, bool IsClosable = true)
		{
			if (_infoB is not null)
			{
				_infoB.Title = Title;
				_infoB.Message = Message;
				_infoB.Severity = severity;
				_infoB.IsClosable = IsClosable;
				_infoB.IsOpen = true;
				_infoB.IsIconVisible = true;
			}
		}

		public void Message(string Title, string Message, TimeSpan autoclose, InfoBarSeverity severity = InfoBarSeverity.Informational)
		{
			this.Message(Title, Message, severity, false);
			_timer.Interval = autoclose;
			_timer.Start();
		}

		public void Message(FrameworkElement content)
		{
			if (_infoB is not null)
			{
				_infoB.IsClosable = false;
				_infoB.IsIconVisible = false;
				_infoB.Content = content;
				_infoB.IsOpen = true;
			}
		}

		public void Close() => _infoB?.IsOpen = false;
		
		public void Open() => _infoB?.IsOpen = true;

		public InfoBar GetInfoBar() => _infoB!;

		public void SetInfoBar(InfoBar infoBar)
		{
			if (_infoB is null)
				_infoB = infoBar;
		}

	}
}
