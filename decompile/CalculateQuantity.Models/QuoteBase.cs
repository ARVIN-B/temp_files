using System;
using System.Collections.Generic;

namespace CalculateQuantity.Models;

public class QuoteBase
{
	public Guid QuoteId { get; set; }

	public Guid? OwningBusinessUnit { get; set; }

	public Guid? PriceLevelId { get; set; }

	public Guid? OpportunityId { get; set; }

	public string QuoteNumber { get; set; }

	public int RevisionNumber { get; set; }

	public string? Name { get; set; }

	public int? PricingErrorCode { get; set; }

	public string? Description { get; set; }

	public decimal? DiscountAmount { get; set; }

	public decimal? FreightAmount { get; set; }

	public decimal? TotalAmount { get; set; }

	public decimal? TotalLineItemAmount { get; set; }

	public decimal? TotalLineItemDiscountAmount { get; set; }

	public decimal? TotalAmountLessFreight { get; set; }

	public DateTime? EffectiveFrom { get; set; }

	public decimal? TotalTax { get; set; }

	public decimal? TotalDiscountAmount { get; set; }

	public DateTime? EffectiveTo { get; set; }

	public DateTime? ExpiresOn { get; set; }

	public DateTime? ClosedOn { get; set; }

	public DateTime? RequestDeliveryBy { get; set; }

	public int? ShippingMethodCode { get; set; }

	public int? PaymentTermsCode { get; set; }

	public int? FreightTermsCode { get; set; }

	public Guid? CreatedBy { get; set; }

	public DateTime? CreatedOn { get; set; }

	public Guid? ModifiedBy { get; set; }

	public DateTime? ModifiedOn { get; set; }

	public int StateCode { get; set; }

	public int? StatusCode { get; set; }

	public string? ShipToName { get; set; }

	public byte[]? VersionNumber { get; set; }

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

	public Guid? CampaignId { get; set; }

	public Guid? ShipToAddressId { get; set; }

	public string? ShipToContactName { get; set; }

	public Guid? BillToAddressId { get; set; }

	public string? BillToContactName { get; set; }

	public int? TimeZoneRuleVersionNumber { get; set; }

	public Guid? UniqueDscId { get; set; }

	public int? ImportSequenceNumber { get; set; }

	public decimal? ExchangeRate { get; set; }

	public DateTime? OverriddenCreatedOn { get; set; }

	public int? UtcconversionTimeZoneCode { get; set; }

	public Guid? TransactionCurrencyId { get; set; }

	public decimal? TotalLineItemDiscountAmountBase { get; set; }

	public decimal? TotalAmountLessFreightBase { get; set; }

	public decimal? DiscountAmountBase { get; set; }

	public decimal? FreightAmountBase { get; set; }

	public decimal? TotalAmountBase { get; set; }

	public decimal? TotalDiscountAmountBase { get; set; }

	public decimal? TotalTaxBase { get; set; }

	public decimal? TotalLineItemAmountBase { get; set; }

	public Guid? CreatedOnBehalfBy { get; set; }

	public Guid OwnerId { get; set; }

	public Guid? ModifiedOnBehalfBy { get; set; }

	public Guid? CustomerId { get; set; }

	public int OwnerIdType { get; set; }

	public string? CustomerIdName { get; set; }

	public int? CustomerIdType { get; set; }

	public string? CustomerIdYomiName { get; set; }

	public Guid? ProcessId { get; set; }

	public string? ShipToComposite { get; set; }

	public Guid? StageId { get; set; }

	public string? BillToComposite { get; set; }

	public string? TraversedPath { get; set; }

	public Guid? Slaid { get; set; }

	public DateTime? LastOnHoldTime { get; set; }

	public Guid? SlainvokedId { get; set; }

	public int? OnHoldTime { get; set; }

	public string? NewExplorer { get; set; }

	public string? NewDescanbardar { get; set; }

	public string? NewGheymattohoroof { get; set; }

	public DateTime? NewEtebar { get; set; }

	public string? NewNumber { get; set; }

	public Guid? NewStore { get; set; }

	public int? NewQutetype { get; set; }

	public string? NewNoavaran { get; set; }

	public string? EmailAddress { get; set; }

	public int? SkipPriceCalculation { get; set; }

	public Guid? NewReciver { get; set; }

	public DateTime? NewSendDate { get; set; }

	public virtual ICollection<QuoteDetailBase> QuoteDetailBases { get; set; } = new List<QuoteDetailBase>();


	public virtual ICollection<SalesOrderBase> SalesOrderBases { get; set; } = new List<SalesOrderBase>();

}
