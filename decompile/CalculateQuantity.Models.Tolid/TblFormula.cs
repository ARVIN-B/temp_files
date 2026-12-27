using System.Collections.Generic;

namespace CalculateQuantity.Models.Tolid;

public class TblFormula
{
	public int Id { get; set; }

	public string ProductId { get; set; }

	public string FormuaName { get; set; }

	public string? Discription { get; set; }

	public int ProductStoreId { get; set; }

	public int? Exp { get; set; }

	public bool? IsActive { get; set; }

	public virtual ICollection<TblFormulaLine> TblFormulaLines { get; set; } = new List<TblFormulaLine>();


	public virtual ICollection<TblFormulaMaterial> TblFormulaMaterials { get; set; } = new List<TblFormulaMaterial>();


	public virtual ICollection<TblOrderMaterial> TblOrderMaterials { get; set; } = new List<TblOrderMaterial>();


	public virtual ICollection<TblProductionOrder> TblProductionOrders { get; set; } = new List<TblProductionOrder>();

}
