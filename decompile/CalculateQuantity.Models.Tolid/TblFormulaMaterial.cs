namespace CalculateQuantity.Models.Tolid;

public class TblFormulaMaterial
{
	public int FormulaId { get; set; }

	public string MaterialId { get; set; }

	public int UnitId { get; set; }

	public int SecendUnitId { get; set; }

	public decimal Qty { get; set; }

	public int MatrialStoreId { get; set; }

	public virtual TblFormula Formula { get; set; }
}
