namespace CalculateQuantity.Models.Tolid;

public class TblFormulaLine
{
	public int FormulaId { get; set; }

	public int LineId { get; set; }

	public string? Discription { get; set; }

	public virtual TblFormula Formula { get; set; }

	public virtual TblLine Line { get; set; }
}
