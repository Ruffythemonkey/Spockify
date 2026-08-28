using CommunityToolkit.WinUI;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.Windows.Globalization;
using Spockify.Enums;
using Spockify.Extensions;
using Spockify.Views;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text.Json.Serialization;

namespace Spockify.Models
{
	public sealed class AppSettings : INotifyPropertyChanged
	{
		public event PropertyChangedEventHandler? PropertyChanged;

		#region Propertys
		public ElementTheme ElementTheme
		{ get; set => SetProperty(ref field, value, alwaysRun: ChangeTheme, onChanged: this.Save); }
			= ElementTheme.Default;

		public int Volume { get; set => SetProperty(ref field, value, onChanged: CheckVolume); } = 75;

		public double SideMenuWidth { get; set => SetProperty(ref field, value, onChanged: CheckSideMenu); } = 222;

		public bool LoopPlay { get; set => SetProperty(ref field, value, onChanged: this.Save); } = false;

		public bool RandomPlay { get; set => SetProperty(ref field, value, onChanged: this.Save); } = false;

		public string CookieBrowserProfile { get; set => SetProperty(ref field, value, onChanged: this.Save); } = string.Empty;

		public string AudioOutputDevice { get; set => SetProperty(ref field, value, onChanged: this.Save); } = string.Empty;

		public List<string> Tags { get => field ??= _tags.Shuffle().Take(2).ToList(); set => SetProperty(ref field, value); } = null!;

		public bool DanceMode { get; set => SetProperty(ref field, value, onChanged: this.Save); } = false;

		public string SelectedLanguage { get; set => SetProperty(ref field, value, onChanged: SwitchLanguage); } = ApplicationLanguages.Languages.FirstOrDefault()!;

		public UpdateTime CheckforUpdate { get; set => SetProperty(ref field, value, onChanged: UpdateChanged); } 
		= UpdateTime.Daily;

		public DateTime LastUpdate { get; set => SetProperty(ref field, value, onChanged: UpdateChanged); } 
		= DateTime.MinValue;

		[JsonIgnore]
		public string UpdateString
		{
			get =>
				  string
				.Format("EnvUpdateLast"
				.GetLocalized()!, LastUpdate.ToString("f"))
				+ "\n"
				+ string
				.Format("EnvUpdateNext"
				.GetLocalized()!, LastUpdate.Add(CheckforUpdate.GetTimeSpan()).ToString("f"));
		}
		#endregion

		#region Const

		public readonly string[] _languages = ["en", "de"];

		public readonly double SideMenuMaxWidth = 600;
		public readonly double SideMenuMinWidth = 120;

		public readonly string[] _tags = ["#tekk","#80s","#70s","#schlaga","#soul"
		,"#gaming","#pop","#rock","#dance","#classic","#90s","#rap"
		,"#anime"];

		#endregion

		#region Methodes
		private void UpdateChanged()
		{
			PropertyChanged?.Invoke(this, new(nameof(UpdateString)));
			this.Save();
		}
		private void SwitchLanguage()
		{
			if (SelectedLanguage is null || !_languages.Contains(SelectedLanguage))
			{
				SelectedLanguage = ApplicationLanguages.Languages.FirstOrDefault() switch
				{
					var s when s?.StartsWith("de", StringComparison.OrdinalIgnoreCase) == true => "de",
					_ => "en"
				};
			}
			this.Save();
			if (AppSettingsExtensions.IsAppSettingsLoaded)
			{
				SwitchLanguageInternal();
			}
		}

		public void SwitchLanguageInternal()
		{
			ApplicationLanguages.PrimaryLanguageOverride = SelectedLanguage;
			App.ReloadResources();
			ShellPage page = new();
			
			App.MainWindow.Content = null;
			App.MainWindow.Content = page;
			ChangeTheme();
			App.NavigationService.Navigate<OptionsPage>();
		}

		public void ChangeTheme()
		{
			if (App.MainWindow?.Content is FrameworkElement element)
			{
				App.MainWindow.AppWindow.TitleBar.PreferredTheme = ElementTheme switch
				{
					ElementTheme.Default => TitleBarTheme.UseDefaultAppMode,
					ElementTheme.Dark => TitleBarTheme.Dark,
					ElementTheme.Light => TitleBarTheme.Light,
					_ => TitleBarTheme.UseDefaultAppMode
				};
				element.RequestedTheme = this.ElementTheme;
			}
		}
		private void CheckSideMenu()
		{
			if (SideMenuWidth < SideMenuMinWidth || SideMenuWidth > SideMenuMaxWidth)
			{
				SideMenuWidth = 222;
				return;
			}
			this.Save();
		}
		private void CheckVolume()
		{
			if (Volume < 0 || Volume > 100)
			{
				Volume = 100;
				return;
			}
			this.Save();
		}
		private void SetProperty<T>(ref T field, T value, Action? onChanged = null, [CallerMemberName] string propertyName = "", Action? alwaysRun = null)
		{
			if (!EqualityComparer<T>.Default.Equals(field, value))
			{
				field = value;
				onChanged?.Invoke();
				PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
			}
			alwaysRun?.Invoke();
		}
		#endregion
	}
}
