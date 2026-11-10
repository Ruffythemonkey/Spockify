using escsoft.Process.win32;
using System.Diagnostics;
using System.Reflection;

namespace Spockify.SrvPy
{
	public class PyServer
	{

		private static CancellationTokenSource? _closeServer;

		public static bool IsServerRunning { get => _closeServer is not null; }

		public static async Task StopEmbeddedServer()
		{
			if (_closeServer is not null)
				await _closeServer.CancelAsync();
			_closeServer = null;
		}

		public static async Task RunEmbeddedServerAsync(CancellationToken ct = default, HttpClient? client = null)
		{

			if (IsServerRunning)
				await StopEmbeddedServer();

			_closeServer = CancellationTokenSource.CreateLinkedTokenSource(ct);

			var token = _closeServer.Token;

			var asm = Assembly.GetExecutingAssembly();
			using Stream res = asm.GetManifestResourceStream("Spockify.SrvPy.srv.py")
				?? throw new FileNotFoundException("Resource server.py nicht gefunden.");


			if (!YtDlpManager.IsInstalled())
			{
				await Helpers.Client.WithClient<bool>(client, async cli =>
				{
					return await YtDlpManager.EnsureLatestAsync(cli, ct);
				});
			}

			var pythonFile = Path.Combine(Phyton.InstallDir, "python.exe");
			var workingDir = Phyton.InstallDir;



			var psi = new ProcessStartInfo
			{
				FileName = pythonFile,
				WorkingDirectory = workingDir,
				ArgumentList = { "-u", "-" },
				RedirectStandardInput = true,   // nur stdin wird gebraucht
				UseShellExecute = false,
				CreateNoWindow = true
			};

			using var proc = ProcessEx.StartupJob(psi)!;

			try
			{
				await res.CopyToAsync(proc.StandardInput.BaseStream, token);
				proc.StandardInput.Close();         // EOF, sonst wartet Python ewig


				await proc.WaitForExitSafeAsync(token);
			}
			finally
			{
				if (!proc.HasExited)
					proc.Kill(entireProcessTree: true);

				_closeServer = null;
			}
		}
	}
}
