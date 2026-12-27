using System;
using System.Collections.Generic;

namespace CalculateQuantity.Models.Tolid;

public class TblProductionOrder
{
	public string Id { get; set; }

	public Guid? AtpitemId { get; set; }

	public bool IsProduce { get; set; }

	public DateTime CreationTime { get; set; }

	public string Name { get; set; }

	public long Code { get; set; }

	public string ProductId { get; set; }

	public int? LineId { get; set; }

	public decimal Kavities { get; set; }

	public decimal ActiveKavities { get; set; }

	public int Cycle { get; set; }

	public decimal StartUpTime { get; set; }

	public int? FormulId { get; set; }

	public DateTime Pdate { get; set; }

	public string CearationTime { get; set; }

	public decimal ProductQty { get; set; }

	public int ProductStore { get; set; }

	public int? RealQty { get; set; }

	public string? Barcode { get; set; }

	public decimal? Waste { get; set; }

	public int? WasteUnitId { get; set; }

	public bool? IsCheked { get; set; }

	public string? WasteTrackingCode { get; set; }

	public decimal? OkQty { get; set; }

	public int? OkqtyUnitId { get; set; }

	public DateTime ExpireDate { get; set; }

	public string? ReqNo { get; set; }

	public string? DocNo { get; set; }

	public bool? IsCompleted { get; set; }

	public virtual Atpitem? Atpitem { get; set; }

	public virtual TblBarcode? BarcodeNavigation { get; set; }

	public virtual TblFormula? Formul { get; set; }

	public virtual TblLine? Line { get; set; }

	public virtual ICollection<TblBarcode> TblBarcodes { get; set; } = new List<TblBarcode>();


	public virtual ICollection<TblOrderBarcode> TblOrderBarcodes { get; set; } = new List<TblOrderBarcode>();


	public virtual ICollection<TblOrderExMaterial> TblOrderExMaterials { get; set; } = new List<TblOrderExMaterial>();


	public virtual ICollection<TblOrderMaterial> TblOrderMaterials { get; set; } = new List<TblOrderMaterial>();


	public virtual ICollection<TblOrderPersonel> TblOrderPersonels { get; set; } = new List<TblOrderPersonel>();


	public virtual ICollection<TblOrderWaste> TblOrderWastes { get; set; } = new List<TblOrderWaste>();


	public virtual ICollection<TblShiptProgram> TblShiptPrograms { get; set; } = new List<TblShiptProgram>();

}
