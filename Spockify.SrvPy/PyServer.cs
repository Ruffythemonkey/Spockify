using escsoft.Process.win32;
using System.Diagnostics;
using System.Reflection;

namespace Spockify.SrvPy
{
	public class PyServer
	{

		public static async Task RunEmbeddedServerAsync(CancellationToken ct = default)
		{

			var asm = Assembly.GetExecutingAssembly();
			using Stream res = asm.GetManifestResourceStream("Spockify.SrvPy.srv.py")
				?? throw new FileNotFoundException("Resource server.py nicht gefunden.");


			if (!YtDlpManager.IsInstalled())
			{
				await YtDlpManager.EnsureLatestAsync(ct);
			}

			var pythonFile = Path.Combine(SrvPy.Phyton.InstallDir, "python.exe");
			var workingDir = SrvPy.Phyton.InstallDir;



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
				await res.CopyToAsync(proc.StandardInput.BaseStream, ct);
				proc.StandardInput.Close();         // EOF, sonst wartet Python ewig

				
				await proc.WaitForExitSafeAsync(ct);
			}
			finally
			{
				if (!proc.HasExited)
					proc.Kill(entireProcessTree: true);
			}
		}
	}
}
