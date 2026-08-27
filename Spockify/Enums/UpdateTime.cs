using CommunityToolkit.WinUI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Spockify.Enums
{
	public enum UpdateTime
	{
		Daily,
		Weekly,
		Monthly
	}

	public static class UpdateTimeExtension
	{
		public static TimeSpan GetTimeSpan(this UpdateTime time)
		{
			return time switch
			{
				UpdateTime.Daily => TimeSpan.FromDays(1),
				UpdateTime.Weekly => TimeSpan.FromDays(7),
				UpdateTime.Monthly => TimeSpan.FromDays(31),
				_ => TimeSpan.FromDays(1)
			};
		}

		public static DateTime GetDateTime(this UpdateTime time, DateTime date)
			=> date.Add(time.GetTimeSpan());

		public static string GetLocalization(this UpdateTime time)
			=> time.ToString().GetLocalized() ?? throw new NotImplementedException($"{time.ToString()} not found in localization");

		public static string[] GetStrings(this UpdateTime time)
			=> Enum.GetNames<UpdateTime>();

		public static string[] GetLocalizationStrings(this UpdateTime time)
		=> time.GetStrings().Select(x => x.GetLocalized()!).ToArray();
	}
}
