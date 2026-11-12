using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using Spockify.SrvPy;

namespace Spockify.Services
{
	internal class EmbeddedServerService
	{
		private CancellationTokenSource _tokenSource = new();

		public bool IsServerIsRunning => SrvPy.PyServer.IsServerRunning;

		public async Task RunServer()
		{
			using HttpClient client = App.Http();
			await PyServer.RunEmbeddedServerAsync(_tokenSource.Token, client);
		}

		public async Task UpdateServerEnviroments()
		{
			using HttpClient client = App.Http();
			await SrvPy.YtDlpManager.EnsureLatestAsync(client);
		}

		public async Task StopServer()
		=> await _tokenSource.CancelAsync();


	}
}
