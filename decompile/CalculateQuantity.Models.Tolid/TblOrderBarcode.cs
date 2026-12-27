using System;

namespace CalculateQuantity.Models.Tolid;

public class TblOrderBarcode
{
	public string PorderId { get; set; }

	public string Barcode { get; set; }

	public DateTime Date { get; set; }

	public decimal MaterialQty { get; set; }

	public bool IsIn { get; set; }

	public virtual TblBarcode BarcodeNavigation { get; set; }

	public virtual TblProductionOrder Porder { get; set; }
}
