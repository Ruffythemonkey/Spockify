using Spockify.Enums;
using Spockify.Models;
using Spockify.Services;
using System;
using System.IO;
using System.Threading.Tasks;

namespace Spockify.Extensions
{
	public static class AppSettingsMethodes
	{
		extension(AppSettings _settings)
		{

			/// <summary>
			/// timed base update check for enviroment
			/// </summary>
			/// <param name="forceCheck">force starting check</param>
			/// <returns></returns>
			public async Task UpdateCheck(bool forceCheck = false)
			{
				var server = App.GetService<EmbeddedServerService>();
				if (!server.IsServerIsRunning)
				{
					await server.RunServer();
				}

				await ActivationService.isReady.Task;


				if (_settings.LastUpdate == DateTime.MinValue
					|| DateTime.Now >= _settings.LastUpdate.Add(_settings.CheckforUpdate.GetTimeSpan())
					|| !File.Exists(LocalDataAppPath.LocalDataFile("yt-dlp.exe"))
					|| forceCheck)
				{
					var envDialog = new ContentDialogs.EnviromentLoadingContentDialog();
					var result = await envDialog.UpgradeEnviroment();

					if (result)
						_settings.LastUpdate = DateTime.Now;
				}
			}

		}
	}
}
