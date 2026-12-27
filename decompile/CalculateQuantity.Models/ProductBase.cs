using System;
using System.Collections.Generic;

namespace CalculateQuantity.Models;

public class ProductBase
{
	public Guid ProductId { get; set; }

	public Guid? DefaultUoMscheduleId { get; set; }

	public Guid? SubjectId { get; set; }

	public Guid OrganizationId { get; set; }

	public string? Name { get; set; }

	public Guid? DefaultUoMid { get; set; }

	public Guid? PriceLevelId { get; set; }

	public string? Description { get; set; }

	public int? ProductTypeCode { get; set; }

	public string? ProductUrl { get; set; }

	public decimal? Price { get; set; }

	public bool? IsKit { get; set; }

	public string ProductNumber { get; set; }

	public string? Size { get; set; }

	public decimal? CurrentCost { get; set; }

	public decimal? StockVolume { get; set; }

	public decimal? StandardCost { get; set; }

	public decimal? StockWeight { get; set; }

	public int? QuantityDecimal { get; set; }

	public decimal? QuantityOnHand { get; set; }

	public bool? IsStockItem { get; set; }

	public string? SupplierName { get; set; }

	public string? VendorName { get; set; }

	public string? VendorPartNumber { get; set; }

	public DateTime? CreatedOn { get; set; }

	public DateTime? ModifiedOn { get; set; }

	public Guid? CreatedBy { get; set; }

	public int StateCode { get; set; }

	public Guid? ModifiedBy { get; set; }

	public int? StatusCode { get; set; }

	public byte[]? VersionNumber { get; set; }

	public DateTime? OverriddenCreatedOn { get; set; }

	public Guid? TransactionCurrencyId { get; set; }

	public decimal? ExchangeRate { get; set; }

	public int? UtcconversionTimeZoneCode { get; set; }

	public int? ImportSequenceNumber { get; set; }

	public int? TimeZoneRuleVersionNumber { get; set; }

	public decimal? CurrentCostBase { get; set; }

	public decimal? PriceBase { get; set; }

	public decimal? StandardCostBase { get; set; }

	public Guid? ModifiedOnBehalfBy { get; set; }

	public Guid? CreatedOnBehalfBy { get; set; }

	public Guid? StageId { get; set; }

	public Guid? ProcessId { get; set; }

	public Guid? EntityImageId { get; set; }

	public int ProductStructure { get; set; }

	public string? VendorId { get; set; }

	public Guid? ParentProductId { get; set; }

	public string? TraversedPath { get; set; }

	public DateTime? ValidToDate { get; set; }

	public DateTime? ValidFromDate { get; set; }

	public string? HierarchyPath { get; set; }

	public Guid? ModifiedByExternalParty { get; set; }

	public Guid? CreatedByExternalParty { get; set; }

	public double? NewKarton { get; set; }

	public int? NewAnbar { get; set; }

	public decimal? NewMojoodi { get; set; }

	public string? NewGtin { get; set; }

	public string? NewIrc { get; set; }

	public string? NewEnglishonvan { get; set; }

	public Guid? NewDastebandi { get; set; }

	public string? NewTejariName { get; set; }

	public string? New2tejariName { get; set; }

	public string? New3tejariName { get; set; }

	public decimal? NewAbaad { get; set; }

	public bool? IsReparented { get; set; }

	public virtual ICollection<ProductBase> InverseParentProduct { get; set; } = new List<ProductBase>();


	public virtual ICollection<InvoiceDetailBase> InvoiceDetailBases { get; set; } = new List<InvoiceDetailBase>();


	public virtual ProductBase? ParentProduct { get; set; }

	public virtual ICollection<QuoteDetailBase> QuoteDetailBases { get; set; } = new List<QuoteDetailBase>();


	public virtual ICollection<SalesOrderDetailBase> SalesOrderDetailBases { get; set; } = new List<SalesOrderDetailBase>();

}
