using System;

namespace CalculateQuantity.Models.Tolid;

public class Atpatpitem
{
	public int AtpitemId { get; set; }

	public int Atpid { get; set; }

	public int? ProductionQty { get; set; }

	public int? ProductedQty { get; set; }

	public DateTime CreatedOn { get; set; }

	public virtual TblAtp Atp { get; set; }

	public virtual Atpitem Atpitem { get; set; }
}
