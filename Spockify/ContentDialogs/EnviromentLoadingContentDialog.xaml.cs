using CommunityToolkit.WinUI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Spockify.Extensions;
using Spockify.Services;
using System;
using System.Threading.Tasks;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Spockify.ContentDialogs;


/// <summary>
/// An empty page that can be used on its own or navigated to within a Frame.
/// </summary>
public sealed partial class EnviromentLoadingContentDialog : Page, IDisposable
{

	public EnviromentLoadingContentDialog()
	{
		InitializeComponent();
	}

	private ContentDialog? _contentDialog = new()
	{
		XamlRoot = App.MainWindow.Content.XamlRoot,
		RequestedTheme = App.Settings.ElementTheme,
		IsPrimaryButtonEnabled = false
	};

	private bool dispoable = true;

	public void Dispose()
	{
		if (dispoable)
		{
			_contentDialog = null;
		}

		dispoable = false;
	}

	~EnviromentLoadingContentDialog() { }

	public async Task<bool> UpgradeEnviroment()
	{
		try
		{
			_contentDialog!.Content = this;
			_ = _contentDialog!.ShowAsync();
			EnviromentsService service = App.GetService<EnviromentsService>();
			await service.YtDlpForceUpdateAsync();
			await service.UpgradeNodeJs();
			return true;
		}
		catch (Exception ex)
		{
			ex.UiErrorMessage();
			return false;
		}
		finally
		{
			_contentDialog!.Hide();
			ProgressRing.IsActive = false;
			this.Dispose();
		}
	}
}
