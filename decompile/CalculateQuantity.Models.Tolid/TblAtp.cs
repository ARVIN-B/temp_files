using System;
using System.Collections.Generic;

namespace CalculateQuantity.Models.Tolid;

public class TblAtp
{
	public Guid Atpid { get; set; }

	public string Number { get; set; }

	public DateTime StartDate { get; set; }

	public DateTime EndDate { get; set; }

	public string? MpsNumber { get; set; }

	public DateTime CreatedOn { get; set; }

	public short Year { get; set; }

	public string Month { get; set; }

	public string Daheh { get; set; }

	public virtual ICollection<Atpitem> Atpitems { get; set; } = new List<Atpitem>();

}
