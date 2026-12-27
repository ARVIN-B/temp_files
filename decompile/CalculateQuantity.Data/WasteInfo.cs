using System.ComponentModel;

namespace CalculateQuantity.Data;

public class WasteInfo
{
	[DisplayName("ردیف")]
	public int Radif { get; set; }

	[DisplayName("نام محصول")]
	public string ProductName { get; set; }

	[ExcludeFromExcel]
	[DisplayName("کد محصول")]
	public string ProductCode { get; set; }

	[DisplayName("نوع ضایعات")]
	public string WasteName { get; set; }

	[DisplayName("واحد ضایعات")]
	public string WasteUnit { get; set; }

	[ExcludeFromExcel]
	[DisplayName("کد  ضایعات")]
	public string WasteCode { get; set; }

	[DisplayName("مقدار ضایعات")]
	public decimal Qty { get; set; }

	[DisplayName("درصد ضایعات")]
	public decimal QtyPercent { get; set; }

	[DisplayName("درصد ضایعات به کل")]
	public decimal QtyPercentToTotal { get; set; }
}
