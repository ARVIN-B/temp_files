using System;

namespace CalculateQuantity.Models.Tolid;

public class AtpitemItem
{
	public Guid AtpitemItemId { get; set; }

	public Guid AtpitemId { get; set; }

	public Guid Atpid { get; set; }

	public int? ProductionQty { get; set; }

	public int? ProductedQty { get; set; }

	public DateTime CreatedOn { get; set; }
}
