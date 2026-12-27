using System.Collections.Generic;

namespace CalculateQuantity.Models.Tolid;

public class TblMachin
{
	public int Id { get; set; }

	public string? Name { get; set; }

	public string? Code { get; set; }

	public string? Model { get; set; }

	public virtual ICollection<TblLineMachin> TblLineMachins { get; set; } = new List<TblLineMachin>();

}
