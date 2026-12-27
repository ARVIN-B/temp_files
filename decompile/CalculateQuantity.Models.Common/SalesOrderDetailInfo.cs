using System;
using System.ComponentModel;
using System.Globalization;

namespace CalculateQuantity.Models.Common;

public class SalesOrderDetailInfo
{
	[DisplayName(" ردیف ")]
	public int Radif { get; set; }

	[DisplayName(" عنوان ")]
	public string Title { get; set; }

	[DisplayName(" تاریخ ")]
	public DateTime DateInput { get; set; }

	[DisplayName(" تاریخ ")]
	public string Date => DateInput.ToString("yyyy/MM/dd", CultureInfo.GetCultureInfo("fa-ir", "fa"));

	[DisplayName(" مقدار ")]
	public decimal Amount { get; set; }

	[DisplayName(" بدهکار ")]
	public decimal Debtor
	{
		get
		{
			if (!(Amount > 0m))
			{
				return 0m;
			}
			return Amount;
		}
	}

	[DisplayName(" بستانکار ")]
	public decimal Creditor
	{
		get
		{
			if (!(Amount < 0m))
			{
				return 0m;
			}
			return Math.Abs(Amount);
		}
	}

	[DisplayName(" مقدار همیشه مثبت ")]
	public decimal AmountAbs => Math.Abs(Amount);

	[DisplayName("مانده کلی")]
	public static decimal BalanceStatic { get; set; }

	[DisplayName("مانده ردیف")]
	public decimal Balance { get; set; }

	[DisplayName(" شناسه کالا ")]
	public string ProductId { get; set; }

	[DisplayName(" ایجاد شده در ")]
	public string CreatedOn { get; set; }

	[DisplayName(" پیشفاکتور ایجاد شده در ")]
	public string QouteCreatedOn { get; set; }

	public SalesOrderDetailInfo(string title, decimal amount, DateTime? date)
	{
		Title = title;
		Amount = amount;
		DateInput = date.GetValueOrDefault(DateTime.Now);
		Balance = Debtor - Creditor + BalanceStatic;
		BalanceStatic = Balance;
	}
}
