namespace CalculateQuantity.Models.Tolid;

public class TblOrderExMaterial
{
	public string OrderId { get; set; }

	public string MaterialId { get; set; }

	public int MaterialStore { get; set; }

	public decimal? MatrialQty { get; set; }

	public int? MaterialUnitId { get; set; }

	public string? Barcode { get; set; }

	public bool? IsChecked { get; set; }

	public bool? QcChecked { get; set; }

	public bool? IsSentToStore { get; set; }

	public string? DocNo { get; set; }

	public virtual TblBarcode? BarcodeNavigation { get; set; }

	public virtual TblProductionOrder Order { get; set; }
}
