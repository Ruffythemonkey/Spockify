using Spockify.Models;
using Spockify.Services;
using System;
using System.Threading.Tasks;

namespace Spockify.Extensions
{
	public static class AppSettingsMethodes
	{
		extension(AppSettings _settings)
		{
			public async Task UpdateCheck()
			{
				await ActivationService.isReady.Task;
				if (_settings.LastUpdate == DateTime.MinValue
					|| DateTime.Now >= _settings.LastUpdate.Add(_settings.CheckforUpdate))
				{
					await ContentDialogs.EnviromentLoadingContentDialog
						.EnviromentLoadingDialog
						.ShowAsync();
				}
				_settings.LastUpdate = DateTime.Now;
			}

		}
	}
}
