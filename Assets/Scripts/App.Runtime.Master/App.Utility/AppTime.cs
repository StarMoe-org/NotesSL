using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using App.Master;
using Fwk.Generic;
using Fwk.Localization;
using UnityEngine;

namespace App.Utility
{
	public static class AppTime
	{
		private static readonly string[] NightRangeTimeFormats;

		private static readonly string[] MasterTimeOfDayFormats;

		private static readonly TimeSpan OnlineThreshold;

		private static DateTime _dailyResetTimeUtc;

		private static readonly DateTime MinValueUtc;

		private static readonly long OneDayTicks;

		private static readonly long OneWeekTicks;

		private static TimeZoneInfo? _serviceTimeZone;

		public static DateTime Now => ServerClock.UtcNow.AddHours(9.0);

		public static DateTime UtcNow => ServerClock.UtcNow;

		private static TimeZoneInfo ServiceTimeZone
		{
			get
			{
				TimeZoneInfo timeZoneInfo = _serviceTimeZone;
				if (timeZoneInfo == null)
				{
					timeZoneInfo = (_serviceTimeZone = ResolveServiceTimeZone());
				}
				return timeZoneInfo;
			}
		}

		public static bool IsUnset(string? masterDateTimeString)
		{
			if (string.IsNullOrEmpty(masterDateTimeString))
			{
				return true;
			}
			return masterDateTimeString == "null";
		}

		public static DateTime ParseMasterDateTime(string masterDateTimeString)
		{
			return DateTime.Parse(masterDateTimeString, CultureInfo.InvariantCulture);
		}

		public static DateTime? ParseMasterDateTimeOrNull(string? masterDateTimeString)
		{
			DateTime? dateTime;
			if (TryParseMasterDateTime(masterDateTimeString, out var value))
			{
				dateTime = null;
				dateTime = value;
			}
			else
			{
				dateTime = null;
			}
			return dateTime;
		}

		private static bool TryParseMasterDateTime(string? masterDateTimeString, out DateTime value)
		{
			value = default;
			if (!IsUnset(masterDateTimeString))
			{
				if (!DateTime.TryParse(masterDateTimeString, CultureInfo.InvariantCulture, DateTimeStyles.None, out var result))
				{
					return false;
				}
				DateTime dateTime = result;
				if (dateTime.Kind != DateTimeKind.Unspecified)
				{
					return false;
				}
				value = dateTime;
				return true;
			}
			return false;
		}

		public static bool IsStartedUtc(DateTime startUtc, DateTime nowUtc)
		{
			return startUtc <= nowUtc;
		}

		public static bool IsEndedUtc(DateTime endUtc, DateTime nowUtc)
		{
			return endUtc <= nowUtc;
		}

		public static bool IsWithinPeriodUtc(DateTime startUtc, DateTime endUtc, DateTime nowUtc)
		{
			if (IsStartedUtc(startUtc, nowUtc))
			{
				return !IsEndedUtc(endUtc, nowUtc);
			}
			return false;
		}

		public static DateTime ParseMasterDateTimeToUtc(string masterDateTimeString)
		{
			return ToUtcFromServiceTime(ParseMasterDateTime(masterDateTimeString));
		}

		public static DateTime ParseMasterDateTimeToUtcOrDefault(string? masterDateTimeString, DateTime defaultValue)
		{
			DateTime? dateTime = ParseMasterDateTimeOrNull(masterDateTimeString);
			if (!dateTime.HasValue)
			{
				return defaultValue;
			}
			return ToUtcFromServiceTime(dateTime.Value);
		}

		private static DateTime ToUtcFromServiceTime(DateTime serviceTime)
		{
			return TimeZoneInfo.ConvertTimeToUtc(serviceTime, ServiceTimeZone);
		}

		private static TimeZoneInfo ResolveServiceTimeZone()
		{
			try
			{
				string[] array = new string[3] { "Asia/Tokyo", null, null };
				if ((uint)array.Length >> 1 << 1 == 0)
				{
					throw new IndexOutOfRangeException();
				}
				array[1] = "Tokyo Standard Time";
				array[2] = "JST";
				return FindSystemTimeZoneById(array);
			}
			catch (Exception ex)
			{
				if (ex is TimeZoneNotFoundException)
				{
					UnityEngine.Debug.Log("[AppTime] サービス基準のタイムゾーンがシステムに無いため自前で組み立てます: " + ex.Message);
					TimeSpan timeSpan = default;
					return TimeZoneInfo.CreateCustomTimeZone("JST", new TimeSpan(9, 0, 0), "(GMT+09:00) JST", "JST");
				}
				throw ex;
			}
		}

		private static TimeZoneInfo FindSystemTimeZoneById(params string[] ids)
		{
			string text;
			if (ids.Length < 1)
			{
				text = "";
			}
			else
			{
				text = "";
				long num = 0L;
				while (true)
				{
					string text2 = ids[(nint)num];
					try
					{
						return TimeZoneInfo.FindSystemTimeZoneById(text2);
					}
					catch (Exception ex)
					{
						if (ex is TimeZoneNotFoundException)
						{
							text = text + text2 + ": " + ex.Message + "\n";
							if (num + 1L >= ids.Length)
							{
								break;
							}
							num++;
							continue;
						}
						throw ex;
					}
				}
			}
			throw new TimeZoneNotFoundException(text);
		}

		static AppTime()
		{
			string[] array = new string[2] { "h\\:mm", null };
			if ((uint)array.Length >> 1 << 1 == 0)
			{
				throw new IndexOutOfRangeException();
			}
			array[1] = "hh\\:mm";
			NightRangeTimeFormats = array;
			string[] array2 = new string[4] { "hh\\:mm\\:ss", null, null, null };
			if ((uint)array2.Length >> 1 << 1 == 0)
			{
				throw new IndexOutOfRangeException();
			}
			array2[1] = "h\\:mm\\:ss";
			array2[2] = "hh\\:mm";
			if ((uint)array2.Length >> 2 << 2 == 0)
			{
				throw new IndexOutOfRangeException();
			}
			array2[3] = "h\\:mm";
			MasterTimeOfDayFormats = array2;
			OnlineThreshold = TimeSpan.FromMinutes(5.0);
			_dailyResetTimeUtc = default;
			MinValueUtc = DateTime.SpecifyKind(DateTime.MinValue, DateTimeKind.Utc);
			OneDayTicks = TimeSpan.FromDays(1.0).Ticks;
			OneWeekTicks = TimeSpan.FromDays(7.0).Ticks;
		}
	}
}
