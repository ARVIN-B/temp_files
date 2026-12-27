using System;
using System.Collections.Generic;

namespace CalculateQuantity.Models;

public class QuoteDetailBase
{
	public Guid QuoteDetailId { get; set; }

	public Guid QuoteId { get; set; }

	public Guid? SalesRepId { get; set; }

	public int? LineItemNumber { get; set; }

	public Guid? UoMid { get; set; }

	public Guid? ProductId { get; set; }

	public DateTime? RequestDeliveryBy { get; set; }

	public decimal? Quantity { get; set; }

	public int? PricingErrorCode { get; set; }

	public decimal? ManualDiscountAmount { get; set; }

	public string? ProductDescription { get; set; }

	public decimal? VolumeDiscountAmount { get; set; }

	public decimal? PricePerUnit { get; set; }

	public decimal? BaseAmount { get; set; }

	public decimal? ExtendedAmount { get; set; }

	public string? Description { get; set; }

	public string? ShipToName { get; set; }

	public bool? IsPriceOverridden { get; set; }

	public decimal? Tax { get; set; }

	public string? ShipToLine1 { get; set; }

	public DateTime? CreatedOn { get; set; }

	public string? ShipToLine2 { get; set; }

	public Guid? CreatedBy { get; set; }

	public Guid? ModifiedBy { get; set; }

	public string? ShipToLine3 { get; set; }

	public string? ShipToCity { get; set; }

	public DateTime? ModifiedOn { get; set; }

	public string? ShipToStateOrProvince { get; set; }

	public string? ShipToCountry { get; set; }

	public string? ShipToPostalCode { get; set; }

	public bool? WillCall { get; set; }

	public bool? IsProductOverridden { get; set; }

	public string? ShipToTelephone { get; set; }

	public string? ShipToFax { get; set; }

	public int? ShipToFreightTermsCode { get; set; }

	public Guid? ShipToAddressId { get; set; }

	public string? ShipToContactName { get; set; }

	public byte[]? VersionNumber { get; set; }

	public int? ImportSequenceNumber { get; set; }

	public int? UtcconversionTimeZoneCode { get; set; }

	public DateTime? OverriddenCreatedOn { get; set; }

	public Guid? TransactionCurrencyId { get; set; }

	public decimal? ExchangeRate { get; set; }

	public int? TimeZoneRuleVersionNumber { get; set; }

	public decimal? TaxBase { get; set; }

	public decimal? ExtendedAmountBase { get; set; }

	public decimal? PricePerUnitBase { get; set; }

	public decimal? BaseAmountBase { get; set; }

	public decimal? ManualDiscountAmountBase { get; set; }

	public decimal? VolumeDiscountAmountBase { get; set; }

	public Guid? ModifiedOnBehalfBy { get; set; }

	public Guid? CreatedOnBehalfBy { get; set; }

	public int? SequenceNumber { get; set; }

	public int ProductTypeCode { get; set; }

	public int PropertyConfigurationStatus { get; set; }

	public Guid? ParentBundleId { get; set; }

	public Guid? ProductAssociationId { get; set; }

	public string? NewUniqe { get; set; }

	public decimal? NewCartooncount { get; set; }

	public decimal? NewItemincartooncount { get; set; }

	public int? NewTastype { get; set; }

	public decimal? NewMojoodi { get; set; }

	public Guid? NewAnbar { get; set; }

	public int? NewAvarez { get; set; }

	public int? NewTax { get; set; }

	public int? NewTaxstatus { get; set; }

	public int? NewTakhfif { get; set; }

	public int? NewTasviye { get; set; }

	public decimal? NewFavarez { get; set; }

	public decimal? NewFavarezBase { get; set; }

	public decimal? NewFmalyat { get; set; }

	public decimal? NewFmalyatBase { get; set; }

	public string? ProductName { get; set; }

	public string? QuoteDetailName { get; set; }

	public Guid? ParentBundleIdRef { get; set; }

	public int? SkipPriceCalculation { get; set; }

	public string? ProductNumber { get; set; }

	public virtual ICollection<QuoteDetailBase> InverseParentBundle { get; set; } = new List<QuoteDetailBase>();


	public virtual ICollection<QuoteDetailBase> InverseParentBundleIdRefNavigation { get; set; } = new List<QuoteDetailBase>();


	public virtual QuoteDetailBase? ParentBundle { get; set; }

	public virtual QuoteDetailBase? ParentBundleIdRefNavigation { get; set; }

	public virtual ProductBase? Product { get; set; }

	public virtual QuoteBase Quote { get; set; }

	public virtual ICollection<SalesOrderDetailBase> SalesOrderDetailBases { get; set; } = new List<SalesOrderDetailBase>();

}
