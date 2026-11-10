using Spockify.SrvPy.Helpers;

namespace Spockify.SrvPy.Test
{
	public class UnitTest1
	{

	[Fact]
	public void GetCheckSum()
	{
			var file = Path.Combine(Phyton.InstallDir, "yt-dlp/yt-dlp");
			var sum = ChecksumUtil.GetChecksum(HashingAlgoTypes.SHA512, file); 
	}

		[Fact]
		public async Task FinLatest()
		{
			using HttpClient client = new();

			var  req =  await Phyton.FindLatestEmbedUrl(client);

			bool isInstalled = Phyton.IsInstalled();

			if(req is string && !isInstalled)
			await Phyton.DownloadAndExtract(client, req);
		}

		[Fact]
		public async Task InstallYtdlp()
		{
			//using HttpClient http = new();
			var s = await YtDlpManager.EnsureLatestAsync();
		
		}

		[Fact]
		public async Task TestPyServer()
		{
			using HttpClient cli = new();
			using CancellationTokenSource source = new(); // Sicherheits-Timeout

			Task serverTask = PyServer.RunEmbeddedServerAsync(source.Token);

			// Warten, bis der Server erreichbar ist
			HttpResponseMessage? resp = null;
			for (int i = 0; i < 50; i++)
			{
				if (serverTask.IsFaulted) await serverTask;   // Exception aus dem Server weiterwerfen
				if (serverTask.IsCompleted) Assert.Fail("Server hat sich vorzeitig beendet.");

				try
				{
					resp = await cli.GetAsync("http://127.0.0.1:29128/health", source.Token);
					break;
				}
				catch (HttpRequestException)
				{
					await Task.Delay(200, source.Token);
				}
			}

			Assert.NotNull(resp);
			Assert.True(resp!.IsSuccessStatusCode);
		
			await source.CancelAsync();
		}

		private async void RunSrv(CancellationToken ct) => await PyServer.RunEmbeddedServerAsync(ct); 
	}
}
