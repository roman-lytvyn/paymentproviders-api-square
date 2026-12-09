using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a discount being returned that applies to one or more return line items in an order. Fixed-amount, order-scoped discounts are distributed across all non-zero return line item totals. The amount distributed to each return line item is relative to that item’s contribution to the order subtotal.</summary>
public class OrderReturnDiscount
{
    /// <summary>A unique ID that identifies the returned discount only within this order.</summary>
    [JsonProperty("uid")]
    public string? Uid { get; set; }

    /// <summary>The discount <c>uid</c> from the order that contains the original application of this discount.</summary>
    [JsonProperty("source_discount_uid")]
    public string? SourceDiscountUid { get; set; }

    /// <summary>The catalog object ID referencing CatalogDiscount.</summary>
    [JsonProperty("catalog_object_id")]
    public string? CatalogObjectId { get; set; }

    /// <summary>The version of the catalog object that this discount references.</summary>
    [JsonProperty("catalog_version")]
    public long? CatalogVersion { get; set; }

    /// <summary>The discount's name.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The type of the discount. If it is created by the API, it is <c>FIXED_PERCENTAGE</c> or <c>FIXED_AMOUNT</c>. Discounts that do not reference a catalog object ID must have a type of <c>FIXED_PERCENTAGE</c> or <c>FIXED_AMOUNT</c>. See OrderLineItemDiscountType for possible values</summary>
    /// <seealso cref="OrderLineItemDiscountType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>The percentage of the tax, as a string representation of a decimal number. A value of <c>"7.25"</c> corresponds to a percentage of 7.25%. <c>percentage</c> is not set for amount-based discounts.</summary>
    [JsonProperty("percentage")]
    public string? Percentage { get; set; }

    /// <summary>The total declared monetary amount of the discount. <c>amount_money</c> is not set for percentage-based discounts.</summary>
    [JsonProperty("amount_money")]
    public Money? AmountMoney { get; set; }

    /// <summary>The amount of discount actually applied to this line item. When an amount-based discount is at the order level, this value is different from <c>amount_money</c> because the discount is distributed across the line items.</summary>
    [JsonProperty("applied_money")]
    public Money? AppliedMoney { get; set; }

    /// <summary>Indicates the level at which the <c>OrderReturnDiscount</c> applies. For <c>ORDER</c> scoped discounts, the server generates references in <c>applied_discounts</c> on all <c>OrderReturnLineItem</c>s. For <c>LINE_ITEM</c> scoped discounts, the discount is only applied to <c>OrderReturnLineItem</c>s with references in their <c>applied_discounts</c> field. See OrderLineItemDiscountScope for possible values</summary>
    /// <seealso cref="OrderLineItemDiscountScope"/>
    [JsonProperty("scope")]
    public string? Scope { get; set; }
}
