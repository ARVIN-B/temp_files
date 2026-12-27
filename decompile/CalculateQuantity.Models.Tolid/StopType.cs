using System.Collections.Generic;

namespace CalculateQuantity.Models.Tolid;

public class StopType
{
	public int Id { get; set; }

	public string? Name { get; set; }

	public virtual ICollection<TblShftStop> TblShftStops { get; set; } = new List<TblShftStop>();

}
