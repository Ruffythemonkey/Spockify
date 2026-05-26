using nodeprovider.Helpers;
using nodeprovider.Service;
using System.Threading;
using System.Threading.Tasks;

namespace Spockify.Services
{
	public class EnviromentsService
	{

		public async Task NodeJs(CancellationToken? cancellationToken = null)
			=> await NodeEnviromentService
			.UpgradeNodeJs(cancellationToken ?? new CancellationToken());

		public async Task UpgradeNodeJs(CancellationToken? cancellationToken = null)
			=> await NodeEnviromentService
			.UpgradeNodeJs(cancellationToken ?? new CancellationToken(), true);


		public async Task YtDlp()
			=> await dlpprovider.DlpProvider.CheckDlpEnvAsync();
	}
}
