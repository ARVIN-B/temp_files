using System;
using System.Collections.Generic;

namespace CalculateQuantity.Models;

public class InvoiceBase
{
	public Guid InvoiceId { get; set; }

	public Guid? OpportunityId { get; set; }

	public int? PriorityCode { get; set; }

	public Guid? SalesOrderId { get; set; }

	public Guid? OwningBusinessUnit { get; set; }

	public DateTime? LastBackofficeSubmit { get; set; }

	public Guid? PriceLevelId { get; set; }

	public string InvoiceNumber { get; set; }

	public string? Name { get; set; }

	public string? Description { get; set; }

	public decimal? DiscountAmount { get; set; }

	public decimal? FreightAmount { get; set; }

	public decimal? TotalAmount { get; set; }

	public decimal? TotalLineItemAmount { get; set; }

	public decimal? TotalLineItemDiscountAmount { get; set; }

	public decimal? TotalAmountLessFreight { get; set; }

	public decimal? TotalDiscountAmount { get; set; }

	public Guid? CreatedBy { get; set; }

	public decimal? TotalTax { get; set; }

	public int? ShippingMethodCode { get; set; }

	public int? PaymentTermsCode { get; set; }

	public DateTime? CreatedOn { get; set; }

	public Guid? ModifiedBy { get; set; }

	public DateTime? ModifiedOn { get; set; }

	public int StateCode { get; set; }

	public int? StatusCode { get; set; }

	public string? ShipToName { get; set; }

	public byte[]? VersionNumber { get; set; }

	public int? PricingErrorCode { get; set; }

	public string? ShipToLine1 { get; set; }

	public string? ShipToLine2 { get; set; }

	public string? ShipToLine3 { get; set; }

	public string? ShipToCity { get; set; }

	public string? ShipToStateOrProvince { get; set; }

	public string? ShipToCountry { get; set; }

	public string? ShipToPostalCode { get; set; }

	public bool? WillCall { get; set; }

	public string? ShipToTelephone { get; set; }

	public string? BillToName { get; set; }

	public int? ShipToFreightTermsCode { get; set; }

	public string? ShipToFax { get; set; }

	public string? BillToLine1 { get; set; }

	public string? BillToLine2 { get; set; }

	public string? BillToLine3 { get; set; }

	public string? BillToCity { get; set; }

	public string? BillToStateOrProvince { get; set; }

	public string? BillToCountry { get; set; }

	public string? BillToPostalCode { get; set; }

	public string? BillToTelephone { get; set; }

	public string? BillToFax { get; set; }

	public decimal? DiscountPercentage { get; set; }

	public bool? IsPriceLocked { get; set; }

	public DateTime? DateDelivered { get; set; }

	public DateTime? DueDate { get; set; }

	public int? TimeZoneRuleVersionNumber { get; set; }

	public int? ImportSequenceNumber { get; set; }

	public DateTime? OverriddenCreatedOn { get; set; }

	public decimal? ExchangeRate { get; set; }

	public int? UtcconversionTimeZoneCode { get; set; }

	public Guid? TransactionCurrencyId { get; set; }

	public decimal? TotalLineItemAmountBase { get; set; }

	public decimal? TotalLineItemDiscountAmountBase { get; set; }

	public decimal? TotalTaxBase { get; set; }

	public decimal? TotalAmountLessFreightBase { get; set; }

	public decimal? DiscountAmountBase { get; set; }

	public decimal? TotalAmountBase { get; set; }

	public decimal? FreightAmountBase { get; set; }

	public decimal? TotalDiscountAmountBase { get; set; }

	public Guid? ModifiedOnBehalfBy { get; set; }

	public Guid? CreatedOnBehalfBy { get; set; }

	public Guid OwnerId { get; set; }

	public Guid? CustomerId { get; set; }

	public int? CustomerIdType { get; set; }

	public string? CustomerIdName { get; set; }

	public int OwnerIdType { get; set; }

	public string? CustomerIdYomiName { get; set; }

	public Guid? ProcessId { get; set; }

	public string? ShipToComposite { get; set; }

	public Guid? StageId { get; set; }

	public string? BillToComposite { get; set; }

	public Guid? EntityImageId { get; set; }

	public string? TraversedPath { get; set; }

	public int? OnHoldTime { get; set; }

	public DateTime? LastOnHoldTime { get; set; }

	public Guid? SlainvokedId { get; set; }

	public Guid? Slaid { get; set; }

	public string? NewExplorer { get; set; }

	public bool? NewReginsepidar { get; set; }

	public string? NewActionresult { get; set; }

	public Guid? NewSaletype { get; set; }

	public Guid? NewDeliverylocation { get; set; }

	public string? NewSepidarfactornum { get; set; }

	public string? NewDescanbardar { get; set; }

	public string? NewGheymattohoroof { get; set; }

	public Guid? NewSaletypeBase { get; set; }

	public string? NewNumber { get; set; }

	public Guid? NewStore { get; set; }

	public int? NewInvoicetype { get; set; }

	public string? NewNoavaran { get; set; }

	public bool? NewBarcodeComplete { get; set; }

	public string? EmailAddress { get; set; }

	public int? SkipPriceCalculation { get; set; }

	public Guid? NewProvience { get; set; }

	public Guid? NewState { get; set; }

	public int? NewOstan { get; set; }

	public Guid? NewOostan { get; set; }

	public string? NewNoavaranHavaleh { get; set; }

	public virtual ICollection<InvoiceDetailBase> InvoiceDetailBases { get; set; } = new List<InvoiceDetailBase>();


	public virtual SalesOrderBase? SalesOrder { get; set; }
}
