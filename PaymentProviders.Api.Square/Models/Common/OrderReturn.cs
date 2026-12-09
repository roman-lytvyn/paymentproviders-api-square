using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>The set of line items, service charges, taxes, discounts, tips, and other items being returned in an order.</summary>
public class OrderReturn
{
    /// <summary>A unique ID that identifies the return only within this order.</summary>
    [JsonProperty("uid")]
    public string? Uid { get; set; }

    /// <summary>An order that contains the original sale of these return line items. This is unset for unlinked returns.</summary>
    [JsonProperty("source_order_id")]
    public string? SourceOrderId { get; set; }

    /// <summary>A collection of line items that are being returned.</summary>
    [JsonProperty("return_line_items")]
    public List<OrderReturnLineItem>? ReturnLineItems { get; set; }

    /// <summary>A collection of service charges that are being returned.</summary>
    [JsonProperty("return_service_charges")]
    public List<OrderReturnServiceCharge>? ReturnServiceCharges { get; set; }

    /// <summary>A collection of references to taxes being returned for an order, including the total applied tax amount to be returned. The taxes must reference a top-level tax ID from the source order.</summary>
    [JsonProperty("return_taxes")]
    public List<OrderReturnTax>? ReturnTaxes { get; set; }

    /// <summary>A collection of references to discounts being returned for an order, including the total applied discount amount to be returned. The discounts must reference a top-level discount ID from the source order.</summary>
    [JsonProperty("return_discounts")]
    public List<OrderReturnDiscount>? ReturnDiscounts { get; set; }

    /// <summary>A collection of references to tips being returned for an order.</summary>
    [JsonProperty("return_tips")]
    public List<OrderReturnTip>? ReturnTips { get; set; }

    /// <summary>A positive or negative rounding adjustment to the total value being returned. Adjustments are commonly used to apply cash rounding when the minimum unit of the account is smaller than the lowest physical denomination of the currency.</summary>
    [JsonProperty("rounding_adjustment")]
    public OrderRoundingAdjustment? RoundingAdjustment { get; set; }

    /// <summary>An aggregate monetary value being returned by this return entry.</summary>
    [JsonProperty("return_amounts")]
    public OrderMoneyAmounts? ReturnAmounts { get; set; }
}
