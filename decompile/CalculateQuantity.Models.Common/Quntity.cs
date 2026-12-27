using System.Collections.Generic;

namespace CalculateQuantity.Models.Common;

public class Quntity
{
	public int Row { get; set; }

	public string Code { get; set; }

	public int Store { get; set; }

	public string Name { get; set; }

	public decimal Quantity { get; set; }

	public decimal QuoteQuantity { get; set; }

	public decimal OrderQuantity { get; set; }

	public decimal QuantityONHand { get; set; }

	public decimal QuantityOnProduce { get; set; }

	public decimal BalacedQuantity { get; set; }

	public List<KalaInfo> Infos { get; set; }

	public Quntity()
	{
		Infos = new List<KalaInfo>();
	}
}
