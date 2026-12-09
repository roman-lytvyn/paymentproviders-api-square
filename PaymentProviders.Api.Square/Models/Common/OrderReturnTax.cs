using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a tax being returned that applies to one or more return line items in an order. Fixed-amount, order-scoped taxes are distributed across all non-zero return line item totals. The amount distributed to each return line item is relative to that item’s contribution to the order subtotal.</summary>
public class OrderReturnTax
{
    /// <summary>A unique ID that identifies the returned tax only within this order.</summary>
    [JsonProperty("uid")]
    public string? Uid { get; set; }

    /// <summary>The tax <c>uid</c> from the order that contains the original tax charge.</summary>
    [JsonProperty("source_tax_uid")]
    public string? SourceTaxUid { get; set; }

    /// <summary>The catalog object ID referencing CatalogTax.</summary>
    [JsonProperty("catalog_object_id")]
    public string? CatalogObjectId { get; set; }

    /// <summary>The version of the catalog object that this tax references.</summary>
    [JsonProperty("catalog_version")]
    public long? CatalogVersion { get; set; }

    /// <summary>The tax's name.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Indicates the calculation method used to apply the tax. See OrderLineItemTaxType for possible values</summary>
    /// <seealso cref="OrderLineItemTaxType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>The percentage of the tax, as a string representation of a decimal number. For example, a value of <c>"7.25"</c> corresponds to a percentage of 7.25%.</summary>
    [JsonProperty("percentage")]
    public string? Percentage { get; set; }

    /// <summary>The amount of money applied by the tax in an order.</summary>
    [JsonProperty("applied_money")]
    public Money? AppliedMoney { get; set; }

    /// <summary>Indicates the level at which the <c>OrderReturnTax</c> applies. For <c>ORDER</c> scoped taxes, Square generates references in <c>applied_taxes</c> on all <c>OrderReturnLineItem</c>s. For <c>LINE_ITEM</c> scoped taxes, the tax is only applied to <c>OrderReturnLineItem</c>s with references in their <c>applied_discounts</c> field. See OrderLineItemTaxScope for possible values</summary>
    /// <seealso cref="OrderLineItemTaxScope"/>
    [JsonProperty("scope")]
    public string? Scope { get; set; }
}
