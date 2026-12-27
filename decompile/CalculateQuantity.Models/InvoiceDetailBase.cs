using System;
using System.Collections.Generic;

namespace CalculateQuantity.Models;

public class InvoiceDetailBase
{
	public Guid InvoiceDetailId { get; set; }

	public Guid? SalesRepId { get; set; }

	public bool? IsProductOverridden { get; set; }

	public int? LineItemNumber { get; set; }

	public bool? IsCopied { get; set; }

	public Guid InvoiceId { get; set; }

	public decimal? QuantityBackordered { get; set; }

	public Guid? UoMid { get; set; }

	public Guid? ProductId { get; set; }

	public DateTime? ActualDeliveryOn { get; set; }

	public decimal? Quantity { get; set; }

	public decimal? ManualDiscountAmount { get; set; }

	public string? ProductDescription { get; set; }

	public decimal? VolumeDiscountAmount { get; set; }

	public decimal? PricePerUnit { get; set; }

	public decimal? BaseAmount { get; set; }

	public decimal? QuantityCancelled { get; set; }

	public string? ShippingTrackingNumber { get; set; }

	public decimal? ExtendedAmount { get; set; }

	public string? Description { get; set; }

	public bool? IsPriceOverridden { get; set; }

	public string? ShipToName { get; set; }

	public int? PricingErrorCode { get; set; }

	public decimal? Tax { get; set; }

	public DateTime? CreatedOn { get; set; }

	public string? ShipToLine1 { get; set; }

	public Guid? CreatedBy { get; set; }

	public Guid? ModifiedBy { get; set; }

	public string? ShipToLine2 { get; set; }

	public string? ShipToLine3 { get; set; }

	public DateTime? ModifiedOn { get; set; }

	public string? ShipToCity { get; set; }

	public string? ShipToStateOrProvince { get; set; }

	public string? ShipToCountry { get; set; }

	public string? ShipToPostalCode { get; set; }

	public bool? WillCall { get; set; }

	public string? ShipToTelephone { get; set; }

	public string? ShipToFax { get; set; }

	public int? ShipToFreightTermsCode { get; set; }

	public decimal? QuantityShipped { get; set; }

	public byte[] VersionNumber { get; set; }

	public decimal? ExchangeRate { get; set; }

	public Guid? TransactionCurrencyId { get; set; }

	public int? UtcconversionTimeZoneCode { get; set; }

	public int? TimeZoneRuleVersionNumber { get; set; }

	public int? ImportSequenceNumber { get; set; }

	public DateTime? OverriddenCreatedOn { get; set; }

	public decimal? VolumeDiscountAmountBase { get; set; }

	public decimal? BaseAmountBase { get; set; }

	public decimal? PricePerUnitBase { get; set; }

	public decimal? TaxBase { get; set; }

	public decimal? ExtendedAmountBase { get; set; }

	public decimal? ManualDiscountAmountBase { get; set; }

	public Guid? CreatedOnBehalfBy { get; set; }

	public Guid? ModifiedOnBehalfBy { get; set; }

	public int? SequenceNumber { get; set; }

	public int PropertyConfigurationStatus { get; set; }

	public int ProductTypeCode { get; set; }

	public Guid? ProductAssociationId { get; set; }

	public Guid? ParentBundleId { get; set; }

	public decimal? NewQuantity2 { get; set; }

	public int? NewUnit { get; set; }

	public decimal? NewItemincartooncount { get; set; }

	public decimal? NewCartooncount { get; set; }

	public string? NewUnique { get; set; }

	public int? NewTastype { get; set; }

	public string? NewSerialnumber { get; set; }

	public int? NewAnbar { get; set; }

	public decimal? NewMojoodi { get; set; }

	public Guid? NewStock { get; set; }

	public int? NewTaxstatus { get; set; }

	public int? NewAvarez { get; set; }

	public int? NewTax { get; set; }

	public int? NewTasviye { get; set; }

	public int? NewTakhfif { get; set; }

	public decimal? NewFavarez { get; set; }

	public decimal? NewFavarezBase { get; set; }

	public decimal? NewFmalyat { get; set; }

	public decimal? NewFmalyatBase { get; set; }

	public Guid? NewSubject { get; set; }

	public string? ProductName { get; set; }

	public string? InvoiceDetailName { get; set; }

	public Guid? SalesOrderDetailId { get; set; }

	public Guid? ParentBundleIdRef { get; set; }

	public int? SkipPriceCalculation { get; set; }

	public string? ProductNumber { get; set; }

	public virtual ICollection<InvoiceDetailBase> InverseParentBundle { get; set; } = new List<InvoiceDetailBase>();


	public virtual ICollection<InvoiceDetailBase> InverseParentBundleIdRefNavigation { get; set; } = new List<InvoiceDetailBase>();


	public virtual InvoiceBase Invoice { get; set; }

	public virtual InvoiceDetailBase? ParentBundle { get; set; }

	public virtual InvoiceDetailBase? ParentBundleIdRefNavigation { get; set; }

	public virtual ProductBase? Product { get; set; }

	public virtual SalesOrderDetailBase? SalesOrderDetail { get; set; }
}
