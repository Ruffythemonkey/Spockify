using nodeprovider.Helpers;
using nodeprovider.Service;
using System.Threading;
using System.Threading.Tasks;

namespace Spockify.Services
{
	public class EnviromentsService
	{

		public async Task UpgradeNodeJs(CancellationToken? cancellationToken = null)
			=> await NodeEnviromentService
			.UpgradeNodeJs(cancellationToken ?? new CancellationToken(), true);


		public async Task YtDlpForceUpdateAsync()
			=> await dlpprovider.DlpProvider.ForceCheckDlpEnvAsync();
	}
}
