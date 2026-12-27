namespace CalculateQuantity.Models.Tolid;

public class TblOrderMaterial
{
	public string OrderId { get; set; }

	public int FurmulId { get; set; }

	public int? UnitId { get; set; }

	public int? SecendUintId { get; set; }

	public decimal? Qty { get; set; }

	public virtual TblFormula Furmul { get; set; }

	public virtual TblProductionOrder Order { get; set; }
}
