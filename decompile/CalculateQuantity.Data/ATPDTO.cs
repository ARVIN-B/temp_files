using System;

namespace CalculateQuantity.Data;

public class ATPDTO
{
	public Guid AtpId { get; set; }

	public string AtpNumber { get; set; }

	public string Year { get; set; }

	public string Month { get; set; }

	public string Decimal { get; set; }

	public bool IsValid { get; set; }
}
