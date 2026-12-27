using System;
using System.Globalization;
using System.Runtime.CompilerServices;

namespace CalculateQuantity.Data;

public class TasviyeInfo
{
	public string Name { get; set; }

	public string DateString { get; set; }

	public DateTime? Date => SetDate();

	public decimal LastPay { get; set; }

	public decimal FirsBed { get; set; }

	public decimal Balance { get; set; }

	public int DaysRemain => DateTime.Now.Subtract(Date.GetValueOrDefault(DateTime.Now)).Days;

	public string DayRemainDescription
	{
		get
		{
			DefaultInterpolatedStringHandler defaultInterpolatedStringHandler = new DefaultInterpolatedStringHandler(31, 1);
			defaultInterpolatedStringHandler.AppendLiteral("از زمان آخرین تسویه ");
			defaultInterpolatedStringHandler.AppendFormatted(DaysRemain);
			defaultInterpolatedStringHandler.AppendLiteral(" روز گذشته ");
			return defaultInterpolatedStringHandler.ToStringAndClear();
		}
	}

	public string Description { get; set; }

	private DateTime? SetDate()
	{
		if (!string.IsNullOrWhiteSpace(Name))
		{
			string[] dates = DateString.Split('/');
			PersianCalendar persianCalendar = new PersianCalendar();
			return persianCalendar.ToDateTime(int.Parse(dates[0]), int.Parse(dates[1]), int.Parse(dates[2]), 0, 0, 0, 0);
		}
		return null;
	}
}
