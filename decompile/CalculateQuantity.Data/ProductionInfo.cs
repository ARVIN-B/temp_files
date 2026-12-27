using System.ComponentModel;

namespace CalculateQuantity.Data;

public class ProductionInfo
{
	[DisplayName("ردیف")]
	public int Radif { get; set; }

	[DisplayName("نام محصول")]
	public string ProductName { get; set; }

	[DisplayName("کد محصول")]
	public string ProductCode { get; set; }

	[DisplayName("مقدار برنامه ریزی")]
	public decimal DiongQty { get; set; }

	[DisplayName("مقدار تولید شده")]
	public decimal RealQty { get; set; }

	[DisplayName("مقدار منطبق")]
	public decimal OkQty { get; set; }

	[DisplayName("مقدار نامنطبق")]
	public decimal NotQkQty => RealQty - OkQty;

	[DisplayName("درصد نامنطبق")]
	public decimal NotQkQtyPercent => NotQkQty * 100m / ((RealQty <= 0m) ? 1m : RealQty);

	[DisplayName("درصد تحقق برنامه")]
	public decimal ProgramCompletionRate => OkQty * 100m / ((RealQty <= 0m) ? 1m : RealQty);
}
