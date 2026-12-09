using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>The line item being returned in an order.</summary>
public class OrderReturnLineItem
{
    /// <summary>A unique ID for this return line-item entry.</summary>
    [JsonProperty("uid")]
    public string? Uid { get; set; }

    /// <summary>The <c>uid</c> of the line item in the original sale order.</summary>
    [JsonProperty("source_line_item_uid")]
    public string? SourceLineItemUid { get; set; }

    /// <summary>The name of the line item.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The quantity returned, formatted as a decimal number. For example, <c>"3"</c>. Line items with a <c>quantity_unit</c> can have non-integer quantities. For example, <c>"1.70000"</c>.</summary>
    [JsonProperty("quantity")]
    public string? Quantity { get; set; }

    /// <summary>The unit and precision that this return line item's quantity is measured in.</summary>
    [JsonProperty("quantity_unit")]
    public OrderQuantityUnit? QuantityUnit { get; set; }

    /// <summary>The note of the return line item.</summary>
    [JsonProperty("note")]
    public string? Note { get; set; }

    /// <summary>The CatalogItemVariation ID applied to this return line item.</summary>
    [JsonProperty("catalog_object_id")]
    public string? CatalogObjectId { get; set; }

    /// <summary>The version of the catalog object that this line item references.</summary>
    [JsonProperty("catalog_version")]
    public long? CatalogVersion { get; set; }

    /// <summary>The name of the variation applied to this return line item.</summary>
    [JsonProperty("variation_name")]
    public string? VariationName { get; set; }

    /// <summary>The type of line item: an itemized return, a non-itemized return (custom amount), or the return of an unactivated gift card sale. See OrderLineItemItemType for possible values</summary>
    /// <seealso cref="OrderLineItemItemType"/>
    [JsonProperty("item_type")]
    public string? ItemType { get; set; }

    /// <summary>The CatalogModifiers applied to this line item.</summary>
    [JsonProperty("return_modifiers")]
    public List<OrderReturnLineItemModifier>? ReturnModifiers { get; set; }

    /// <summary>The list of references to <c>OrderReturnTax</c> entities applied to the return line item. Each <c>OrderLineItemAppliedTax</c> has a <c>tax_uid</c> that references the <c>uid</c> of a top-level <c>OrderReturnTax</c> applied to the return line item. On reads, the applied amount is populated.</summary>
    [JsonProperty("applied_taxes")]
    public List<OrderLineItemAppliedTax>? AppliedTaxes { get; set; }

    /// <summary>The list of references to <c>OrderReturnDiscount</c> entities applied to the return line item. Each <c>OrderLineItemAppliedDiscount</c> has a <c>discount_uid</c> that references the <c>uid</c> of a top-level <c>OrderReturnDiscount</c> applied to the return line item. On reads, the applied amount is populated.</summary>
    [JsonProperty("applied_discounts")]
    public List<OrderLineItemAppliedDiscount>? AppliedDiscounts { get; set; }

    /// <summary>The base price for a single unit of the line item.</summary>
    [JsonProperty("base_price_money")]
    public Money? BasePriceMoney { get; set; }

    /// <summary>The total price of all item variations returned in this line item. The price is calculated as <c>base_price_money</c> multiplied by <c>quantity</c> and does not include modifiers.</summary>
    [JsonProperty("variation_total_price_money")]
    public Money? VariationTotalPriceMoney { get; set; }

    /// <summary>The gross return amount of money calculated as (item base price + modifiers price) * quantity.</summary>
    [JsonProperty("gross_return_money")]
    public Money? GrossReturnMoney { get; set; }

    /// <summary>The total amount of tax money to return for the line item.</summary>
    [JsonProperty("total_tax_money")]
    public Money? TotalTaxMoney { get; set; }

    /// <summary>The total amount of discount money to return for the line item.</summary>
    [JsonProperty("total_discount_money")]
    public Money? TotalDiscountMoney { get; set; }

    /// <summary>The total amount of money to return for this line item.</summary>
    [JsonProperty("total_money")]
    public Money? TotalMoney { get; set; }

    /// <summary>The list of references to <c>OrderReturnServiceCharge</c> entities applied to the return line item. Each <c>OrderLineItemAppliedServiceCharge</c> has a <c>service_charge_uid</c> that references the <c>uid</c> of a top-level <c>OrderReturnServiceCharge</c> applied to the return line item. On reads, the applied amount is populated.</summary>
    [JsonProperty("applied_service_charges")]
    public List<OrderLineItemAppliedServiceCharge>? AppliedServiceCharges { get; set; }

    /// <summary>The total amount of apportioned service charge money to return for the line item.</summary>
    [JsonProperty("total_service_charge_money")]
    public Money? TotalServiceChargeMoney { get; set; }
}
