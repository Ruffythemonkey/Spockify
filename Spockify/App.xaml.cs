using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.UI.Xaml;
using Spockify.Extensions;
using Spockify.Helpers;
using Spockify.Models;
using Spockify.Services;
using Spockify.Templates;
using Spockify.ViewModels;
using Spockify.Views;
using System;
using System.Linq;
using System.Net.Http;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace Spockify
{
	/// <summary>
	/// Provides application-specific behavior to supplement the default Application class.
	/// </summary>
	public partial class App : Application
	{

		public static void ReloadResources()
		{
			var mergedDictionaries = Application.Current.Resources.MergedDictionaries;

			var toRemove = mergedDictionaries
				.OfType<SongListTemplates>()
				.ToList();

			foreach (var dict in toRemove)
			{
				mergedDictionaries.Remove(dict);
			}

			mergedDictionaries.Add(new SongListTemplates());
		}


		private static Window? _window;

		/// <summary>
		/// The Main Window :D
		/// </summary>
		public static Window MainWindow { get => _window!; }

		public IHost Host { get; }

		/// <summary>
		/// Service for Analytics
		/// </summary>
		public static AnalyticsService Analytics { get; } = App.GetService<AnalyticsService>();

		/// <summary>
		/// App Settings
		/// </summary>
		public static AppSettings Settings { get; } = AppSettingsExtensions.GetSettings;

		/// <summary>
		/// Global NavigationSystem :-D
		/// </summary>
		public static NavigationService NavigationService { get; } = App.GetService<NavigationService>();

		/// <summary>
		/// Created HttpClient from Factory
		/// </summary>
		/// <returns></returns>
		public static HttpClient Http() => App.GetService<IHttpClientFactory>().CreateClient("default");

		/// <summary>
		/// Ui Message-System
		/// </summary>
		/// <returns></returns>
		public static InfoService AppInfo { get => App.GetService<InfoService>(); }

		/// <summary>
		/// Get Service From Host ;-D
		/// </summary>
		/// <typeparam name="T"></typeparam>
		/// <returns></returns>
		/// <exception cref="ArgumentException"></exception>
		public static T GetService<T>() where T : class
		{
			if ((App.Current as App)!.Host.Services.GetService(typeof(T)) is not T service)
			{
				throw new ArgumentException($"{typeof(T)} needs to be registered in ConfigureServices within App.xaml.cs.");
			}
			return service;
		}

		/// <summary>
		/// Initializes the singleton application object.  This is the first line of authored code
		/// executed, and as such is the logical equivalent of main() or WinMain().
		/// </summary>
		public App()
		{
			InitializeComponent();
			Host = Microsoft.Extensions.Hosting.Host
			.CreateDefaultBuilder()
			.ConfigureLogging(loggin =>
			{
				loggin.AddFilter("Microsoft.EntityFrameworkCore", LogLevel.Warning);
				loggin.AddFilter("System.Net.Http.HttpClient.Default", LogLevel.Warning);
			})
		.ConfigureServices((context, services) =>
		{
			services.AddSingleton<NavigationService>();
			services.AddSingleton<ActivationService>();
			services.AddSingleton<EnviromentsService>();
			services.AddSingleton<PlaylistService>();
			services.AddSingleton<SongEntityService>();
			services.AddSingleton<DragAndDropInstanceHelper>();
			services.AddSingleton<SongCachingService>();
			services.AddSingleton<InfoService>();
			services.AddSingleton<AnalyticsService>();
			services.AddSingleton<DanceModeService>();
			services.AddSingleton<SongListManagerService>();
			services.AddSingleton<DataCacheService>();
			services.AddSingleton<TaskbarManagerService>();
			services.AddSingleton<LastPlayedService>();
			services.AddSingleton<AppPlayer>();
			services.AddSingleton<RadioDataService>();
			services.AddSingleton<EmbeddedServerService>();
			services.AddHttpClient("default", e =>
			{
				e.DefaultRequestHeaders.Add("user-agent", AppPaths.UserAgent);
			});
			//Helpers


			//Pages
			services.AddSingleton<ShellPage>();
			services.AddSingleton<ShellViewModel>();
			services.AddSingleton<SearchPage>();
			services.AddSingleton<SearchViewModel>();
			services.AddSingleton<OptionsPage>();
			services.AddSingleton<OptionsViewModel>();
			services.AddSingleton<PlaylistPage>();
			services.AddSingleton<PlaylistViewModel>();
			services.AddSingleton<MainPage>();
			services.AddSingleton<MainPageViewModel>();
			services.AddSingleton<PlayerControlViewModel>();
			services.AddSingleton<RadioViewModel>();



			//DatabaseContext Entity
			services.AddDbContextFactory<SpockifyDbContext>(options =>
			{
				options.UseSqlite($"Data source={AppPaths.FileDatabase}")
				.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
			});




		})
		.Build();

			//create database when not exist
			using var db = Host.Services.GetService<IDbContextFactory<SpockifyDbContext>>()!.CreateDbContext();
			if (db.Database.EnsureCreated())
			{
				db.Playlists.Add(new() { Id = AppIds._hpId });
				db.Playlists.Add(new() { Id = AppIds._radioId });
				db.SaveChanges();
			}

		}


		/// <summary>
		/// Invoked when the application is launched.
		/// </summary>
		/// <param name="args">Details about the launch request and process.</param>
		protected override void OnLaunched(LaunchActivatedEventArgs args)
		{
			_window = new MainWindow();
			App.GetService<ActivationService>().Init();
		}
	}
}
