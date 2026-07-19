using Microsoft.UI.Xaml.Controls;
using Spockify.Services;
using System;

namespace Spockify.Extensions
{
	public static class ExceptionExtensions
	{
		public static void UiErrorMessage(this Exception ex)
		{
			App.MainWindow.DispatcherQueue
			.TryEnqueue(() 
			=> App.GetService<InfoService>().Message("Error", ex.Message, InfoBarSeverity.Error));
		}
	}
}
