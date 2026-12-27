using System;

namespace CalculateQuantity.Models.Tolid;

public class TblInvoiceBarcode
{
	public Guid InvoiceItemId { get; set; }

	public string Barcode { get; set; }

	public decimal Qty { get; set; }

	public virtual TblBarcode BarcodeNavigation { get; set; }
}
