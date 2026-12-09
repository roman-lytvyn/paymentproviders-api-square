using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Contains all information related to a single order to process with Square, including line items that specify the products to purchase. <c>Order</c> objects also include information about any associated tenders, refunds, and returns. All Connect V2 Transactions have all been converted to Orders including all associated itemization data.</summary>
public class Order
{
    /// <summary>The order's unique ID.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The ID of the seller location that this order is associated with.</summary>
    [JsonProperty("location_id")]
    public string? LocationId { get; set; }

    /// <summary>A client-specified ID to associate an entity in another system with this order.</summary>
    [JsonProperty("reference_id")]
    public string? ReferenceId { get; set; }

    /// <summary>The latest source details of the order. This field reflects the most recent source that interacted with or modified the order, and may change during the order lifecycle. For example: - An order created via API (source.name = "MyPOS") paid with Square Terminal may have source updated to reflect the Terminal application (which uses REGISTER, like POS) - An order updated or completed by a different application may have source updated to reflect that application. To preserve the original source from order creation regardless of subsequent updates, use the <c>creation_source</c> field instead.</summary>
    [JsonProperty("source")]
    public OrderSource? Source { get; set; }

    /// <summary>The ID of the customer associated with the order. You should specify a <c>customer_id</c> on the order (or the payment) to ensure that transactions are reliably linked to customers. Omitting this field might result in the creation of new instant profiles.</summary>
    [JsonProperty("customer_id")]
    public string? CustomerId { get; set; }

    /// <summary>The line items included in the order.</summary>
    [JsonProperty("line_items")]
    public List<OrderLineItem>? LineItems { get; set; }

    /// <summary>The list of all taxes associated with the order. Taxes can be scoped to either <c>ORDER</c> or <c>LINE_ITEM</c>. For taxes with <c>LINE_ITEM</c> scope, an <c>OrderLineItemAppliedTax</c> must be added to each line item that the tax applies to. For taxes with <c>ORDER</c> scope, the server generates an <c>OrderLineItemAppliedTax</c> for every line item. On reads, each tax in the list includes the total amount of that tax applied to the order. __IMPORTANT__: If <c>LINE_ITEM</c> scope is set on any taxes in this field, using the deprecated <c>line_items.taxes</c> field results in an error. Use <c>line_items.applied_taxes</c> instead.</summary>
    [JsonProperty("taxes")]
    public List<OrderLineItemTax>? Taxes { get; set; }

    /// <summary>The list of all discounts associated with the order. Discounts can be scoped to either <c>ORDER</c> or <c>LINE_ITEM</c>. For discounts scoped to <c>LINE_ITEM</c>, an <c>OrderLineItemAppliedDiscount</c> must be added to each line item that the discount applies to. For discounts with <c>ORDER</c> scope, the server generates an <c>OrderLineItemAppliedDiscount</c> for every line item. __IMPORTANT__: If <c>LINE_ITEM</c> scope is set on any discounts in this field, using the deprecated <c>line_items.discounts</c> field results in an error. Use <c>line_items.applied_discounts</c> instead.</summary>
    [JsonProperty("discounts")]
    public List<OrderLineItemDiscount>? Discounts { get; set; }

    /// <summary>A list of service charges applied to the order.</summary>
    [JsonProperty("service_charges")]
    public List<OrderServiceCharge>? ServiceCharges { get; set; }

    /// <summary>Details about order fulfillment. Orders can only be created with at most one fulfillment. However, orders returned by the API might contain multiple fulfillments.</summary>
    [JsonProperty("fulfillments")]
    public List<Fulfillment>? Fulfillments { get; set; }

    /// <summary>A collection of items from sale orders being returned in this one. Normally part of an itemized return or exchange. There is exactly one <c>Return</c> object per sale <c>Order</c> being referenced.</summary>
    [JsonProperty("returns")]
    public List<OrderReturn>? Returns { get; set; }

    /// <summary>The rollup of the returned money amounts.</summary>
    [JsonProperty("return_amounts")]
    public OrderMoneyAmounts? ReturnAmounts { get; set; }

    /// <summary>The net money amounts (sale money - return money).</summary>
    [JsonProperty("net_amounts")]
    public OrderMoneyAmounts? NetAmounts { get; set; }

    /// <summary>A positive rounding adjustment to the total of the order. This adjustment is commonly used to apply cash rounding when the minimum unit of account is smaller than the lowest physical denomination of the currency.</summary>
    [JsonProperty("rounding_adjustment")]
    public OrderRoundingAdjustment? RoundingAdjustment { get; set; }

    /// <summary>The tenders that were used to pay for the order.</summary>
    [JsonProperty("tenders")]
    public List<Tender>? Tenders { get; set; }

    /// <summary>The refunds that are part of this order.</summary>
    [JsonProperty("refunds")]
    public List<Refund>? Refunds { get; set; }

    /// <summary>Application-defined data attached to this order. Metadata fields are intended to store descriptive references or associations with an entity in another system or store brief information about the object. Square does not process this field; it only stores and returns it in relevant API calls. Do not use metadata to store any sensitive information (such as personally identifiable information or card details). Keys written by applications must be 60 characters or less and must be in the character set <c>[a-zA-Z0-9_-]</c>. Entries can also include metadata generated by Square. These keys are prefixed with a namespace, separated from the key with a ':' character. Values have a maximum length of 255 characters. An application can have up to 10 entries per metadata field. Entries written by applications are private and can only be read or modified by the same application. For more information, see Metadata.</summary>
    [JsonProperty("metadata")]
    public Dictionary<string, string>? Metadata { get; set; }

    /// <summary>The timestamp for when the order was created, at server side, in RFC 3339 format (for example, "2016-09-04T23:59:33.123Z").</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>The timestamp for when the order was last updated, at server side, in RFC 3339 format (for example, "2016-09-04T23:59:33.123Z").</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }

    /// <summary>The timestamp for when the order reached a terminal state, in RFC 3339 format (for example "2016-09-04T23:59:33.123Z").</summary>
    [JsonProperty("closed_at")]
    public string? ClosedAt { get; set; }

    /// <summary>The current state of the order. See OrderState for possible values</summary>
    /// <seealso cref="OrderState"/>
    [JsonProperty("state")]
    public string? State { get; set; }

    /// <summary>The version number, which is incremented each time an update is committed to the order. Orders not created through the API do not include a version number and therefore cannot be updated. Read more about working with versions.</summary>
    [JsonProperty("version")]
    public long? Version { get; set; }

    /// <summary>The total amount of money to collect for the order.</summary>
    [JsonProperty("total_money")]
    public Money? TotalMoney { get; set; }

    /// <summary>The total amount of tax money to collect for the order.</summary>
    [JsonProperty("total_tax_money")]
    public Money? TotalTaxMoney { get; set; }

    /// <summary>The total amount of discount money to collect for the order.</summary>
    [JsonProperty("total_discount_money")]
    public Money? TotalDiscountMoney { get; set; }

    /// <summary>The total amount of tip money to collect for the order.</summary>
    [JsonProperty("total_tip_money")]
    public Money? TotalTipMoney { get; set; }

    /// <summary>The total amount of money collected in service charges for the order. Note: <c>total_service_charge_money</c> is the sum of <c>applied_money</c> fields for each individual service charge. Therefore, <c>total_service_charge_money</c> only includes inclusive tax amounts, not additive tax amounts.</summary>
    [JsonProperty("total_service_charge_money")]
    public Money? TotalServiceChargeMoney { get; set; }

    /// <summary>A short-term identifier for the order (such as a customer first name, table number, or auto-generated order number that resets daily).</summary>
    [JsonProperty("ticket_name")]
    public string? TicketName { get; set; }

    /// <summary>Pricing options for an order. The options affect how the order's price is calculated. They can be used, for example, to apply automatic price adjustments that are based on preconfigured pricing rules.</summary>
    [JsonProperty("pricing_options")]
    public OrderPricingOptions? PricingOptions { get; set; }

    /// <summary>A set-like list of Rewards that have been added to the Order.</summary>
    [JsonProperty("rewards")]
    public List<OrderReward>? Rewards { get; set; }

    /// <summary>The net amount of money due on the order.</summary>
    [JsonProperty("net_amount_due_money")]
    public Money? NetAmountDueMoney { get; set; }
}
