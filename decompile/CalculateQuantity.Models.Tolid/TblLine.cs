using System.Collections.Generic;

namespace CalculateQuantity.Models.Tolid;

public class TblLine
{
	public int Id { get; set; }

	public string? Name { get; set; }

	public string? LineNumber { get; set; }

	public string? Discriotion { get; set; }

	public int? Kavities { get; set; }

	public int? ActiveKavities { get; set; }

	public int? Cycle { get; set; }

	public int? StartUpTime { get; set; }

	public virtual ICollection<TblFormulaLine> TblFormulaLines { get; set; } = new List<TblFormulaLine>();


	public virtual ICollection<TblLineMachin> TblLineMachins { get; set; } = new List<TblLineMachin>();


	public virtual ICollection<TblLineRole> TblLineRoles { get; set; } = new List<TblLineRole>();


	public virtual ICollection<TblProductionOrder> TblProductionOrders { get; set; } = new List<TblProductionOrder>();

}
