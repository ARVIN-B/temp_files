using System;
using System.Collections.Generic;

namespace CalculateQuantity.Models.Tolid;

public class TblBarcode
{
	public string Barcode { get; set; }

	public string MateralId { get; set; }

	public string LotNumber { get; set; }

	public int Store { get; set; }

	public string? StoreReceipt { get; set; }

	public string? BuyRecepiet { get; set; }

	public DateTime CreationDate { get; set; }

	public string? ShiftName { get; set; }

	public Guid? ShiftId { get; set; }

	public decimal Quantity { get; set; }

	public string? MatrialName { get; set; }

	public long Counter { get; set; }

	public string? Uid { get; set; }

	public DateTime? CreateOn { get; set; }

	public string? ResidMovaghat { get; set; }

	public virtual TblProductionOrder LotNumberNavigation { get; set; }

	public virtual ICollection<TblInvoiceBarcode> TblInvoiceBarcodes { get; set; } = new List<TblInvoiceBarcode>();


	public virtual ICollection<TblOrderBarcode> TblOrderBarcodes { get; set; } = new List<TblOrderBarcode>();


	public virtual ICollection<TblOrderExMaterial> TblOrderExMaterials { get; set; } = new List<TblOrderExMaterial>();


	public virtual ICollection<TblOrderWaste> TblOrderWastes { get; set; } = new List<TblOrderWaste>();


	public virtual ICollection<TblProductionOrder> TblProductionOrders { get; set; } = new List<TblProductionOrder>();

}
