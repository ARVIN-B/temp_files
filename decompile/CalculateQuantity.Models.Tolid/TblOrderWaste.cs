namespace CalculateQuantity.Models.Tolid;

public class TblOrderWaste
{
	public string OrderId { get; set; }

	public string MatrialId { get; set; }

	public double? Qty { get; set; }

	public string? Barcode { get; set; }

	public int? UnitId { get; set; }

	public int? SecendUnitId { get; set; }

	public bool? IsChecked { get; set; }

	public bool? QcChecked { get; set; }

	public bool? IsSentToStore { get; set; }

	public string? DocNo { get; set; }

	public decimal? WastePercent { get; set; }

	public virtual TblBarcode? BarcodeNavigation { get; set; }

	public virtual TblProductionOrder Order { get; set; }
}
