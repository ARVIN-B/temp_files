using System;
using System.Collections.Generic;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using CalculateQuantity.Models.Common;
using Microsoft.JSInterop;

namespace CalculateQuantity.Data;

public static class Extentions
{
	public struct PersianDate
	{
		public int Year { get; set; }

		public int Month { get; set; }

		public string MonthName { get; set; }

		public int DayOfMonth { get; set; }

		public int DayOfYear { get; set; }

		public int Hour { get; set; }

		public int Minute { get; set; }

		public int Second { get; set; }

		public int Millisecond { get; set; }

		public override string ToString()
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(9, 8);
			defaultInterpolatedStringHandler.AppendFormatted(Year);
			defaultInterpolatedStringHandler.AppendLiteral("/");
			defaultInterpolatedStringHandler.AppendFormatted(Month, "D2");
			defaultInterpolatedStringHandler.AppendLiteral(" (");
			defaultInterpolatedStringHandler.AppendFormatted(MonthName);
			defaultInterpolatedStringHandler.AppendLiteral(") ");
			defaultInterpolatedStringHandler.AppendFormatted(DayOfMonth, "D2");
			defaultInterpolatedStringHandler.AppendLiteral(" ");
			defaultInterpolatedStringHandler.AppendFormatted(Hour, "D2");
			defaultInterpolatedStringHandler.AppendLiteral(":");
			defaultInterpolatedStringHandler.AppendFormatted(Minute, "D2");
			defaultInterpolatedStringHandler.AppendLiteral(":");
			defaultInterpolatedStringHandler.AppendFormatted(Second, "D2");
			defaultInterpolatedStringHandler.AppendLiteral(".");
			defaultInterpolatedStringHandler.AppendFormatted(Millisecond, "D3");
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
	}

	public static void UpdateBalance(this List<SalesOrderDetailInfo> salesOrderDetails)
	{
		SalesOrderDetailInfo.BalanceStatic = 0m;
		foreach (SalesOrderDetailInfo orderDetailInfo in salesOrderDetails)
		{
			orderDetailInfo.Balance = orderDetailInfo.Debtor - orderDetailInfo.Creditor + SalesOrderDetailInfo.BalanceStatic;
			SalesOrderDetailInfo.BalanceStatic = orderDetailInfo.Balance;
		}
	}

	public static ValueTask<object> SaveAs(this IJSRuntime js, string filename, byte[] data)
	{
		return JSRuntimeExtensions.InvokeAsync<object>(js, "saveAsFile", new object[2]
		{
			filename,
			Convert.ToBase64String(data)
		});
	}

	public static string ToPersianString(this DateTime dateTime, string format)
	{
		return dateTime.ToString(format, CultureInfo.GetCultureInfo("fa-ir", "fa"));
	}

	public static DateTime PersianToDateTime(int year, int month, int day)
	{
		return new PersianCalendar().ToDateTime(year, month, day, 0, 0, 0, 0);
	}

	public static DateTime PersianMonthFirstDayToDateTime(int year, int month)
	{
		return PersianToDateTime(year, month, 1);
	}

	public static DateTime PersianMonthLastDayToDateTime(int year, int month)
	{
		return PersianToDateTime(year, month, new PersianCalendar().GetDaysInMonth(year, month));
	}

	public static PersianDate ToPersianDateParts(this DateTime dateTime)
	{
		PersianCalendar persianCalendar = new PersianCalendar();
		PersianDate result = default(PersianDate);
		result.Year = persianCalendar.GetYear(dateTime);
		result.Month = persianCalendar.GetMonth(dateTime);
		result.MonthName = dateTime.ToString("MMMM", new CultureInfo("fa-IR"));
		result.DayOfMonth = persianCalendar.GetDayOfMonth(dateTime);
		result.DayOfYear = persianCalendar.GetDayOfYear(dateTime);
		result.Hour = dateTime.Hour;
		result.Minute = dateTime.Minute;
		result.Second = dateTime.Second;
		result.Millisecond = dateTime.Millisecond;
		return result;
	}
}
