using CommunityToolkit.WinUI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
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

	public static ContentDialog EnviromentLoadingDialog = new EnviromentLoadingContentDialog().ContentDialog; 
	public EnviromentLoadingContentDialog()
	{
		InitializeComponent();
	}

	public ContentDialog ContentDialog
	{
		get {
			if (field == null)
			{
				field = new ContentDialog()
				{

					XamlRoot = App.MainWindow.Content.XamlRoot,
					RequestedTheme = App.Settings.ElementTheme,
					Content = this,
					IsPrimaryButtonEnabled = false,
				};
			}
			field.Loaded += EnviromentLoadingContentDialog_Loaded;
			return field;
		}
	}

	public void Dispose()
	{	
	}

	~EnviromentLoadingContentDialog(){ }

	private void EnviromentLoadingContentDialog_Loaded(object sender, RoutedEventArgs e)
	{
		ContentDialog.Loaded -= EnviromentLoadingContentDialog_Loaded;
		_ = UpgradeEnviroment();
	}

	private async Task UpgradeEnviroment()
	{
		try
		{
			EnviromentsService service = App.GetService<EnviromentsService>();
			await service.YtDlp();
			await service.UpgradeNodeJs();

			ContentDialog.Hide();
			
		}
		catch (Exception ex)
		{
			this.DispatcherQueue.TryEnqueue(() =>
			{
				UserMessage.Severity = InfoBarSeverity.Warning;
				UserMessage.Message = ex.Message;
			});
		}
		finally
		{
			ContentDialog.PrimaryButtonText = "OK".GetLocalized();
			ContentDialog.IsPrimaryButtonEnabled = true;
			ProgressRing.IsActive = false;
		}
	}
}
