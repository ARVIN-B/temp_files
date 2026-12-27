using System;
using System.Globalization;

namespace CalculateQuantity.Data;

public class ProductionDTO
{
	public int Row { get; set; }

	public Guid? ATPId { get; set; }

	public Guid? ATPItemId { get; set; }

	public DateTime From { get; set; }

	public DateTime To { get; set; }

	public string ATPNumber { get; set; }

	public string Date => " بین تاریخ " + From.ToString("yyyy/MM/dd", CultureInfo.GetCultureInfo("fa-ir", "fa")) + " تا " + To.ToString("yyyy/MM/dd", CultureInfo.GetCultureInfo("fa-ir", "fa"));

	public string MPSNumber { get; set; }

	public string OrderNumber { get; set; }

	public string ProductCode { get; set; }

	public string ProductName { get; set; }

	public int RequestedQty { get; set; }

	public decimal ProgramedQTY { get; set; }

	public decimal ProducedQTy { get; set; }
}
