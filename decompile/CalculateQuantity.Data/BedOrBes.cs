using System;
using System.Globalization;

namespace CalculateQuantity.Data;

public class BedOrBes
{
	public string Name { get; set; }

	public int? CodePerson { get; set; }

	public decimal BedAmount { get; set; }

	public decimal BesAmount { get; set; }

	public string DateString { get; set; }

	public DateTime? Date => SetDate();

	public bool IsCenterized { get; set; }

	private DateTime? SetDate()
	{
		try
		{
			if (!string.IsNullOrWhiteSpace(Name))
			{
				string[] dates = DateString.Split('/');
				PersianCalendar persianCalendar = new PersianCalendar();
				return persianCalendar.ToDateTime(int.Parse(dates[0]), int.Parse(dates[1]), int.Parse(dates[2]), 0, 0, 0, 0);
			}
			return null;
		}
		catch
		{
			return null;
		}
	}
}
