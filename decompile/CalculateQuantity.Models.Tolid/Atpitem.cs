using System;
using System.Collections.Generic;

namespace CalculateQuantity.Models.Tolid;

public class Atpitem
{
	public Guid AtpitemId { get; set; }

	public Guid Atpid { get; set; }

	public string ProductCode { get; set; }

	public int RequestQty { get; set; }

	public DateTime CreatedOn { get; set; }

	public virtual TblAtp Atp { get; set; }

	public virtual ICollection<TblProductionOrder> TblProductionOrders { get; set; } = new List<TblProductionOrder>();

}
