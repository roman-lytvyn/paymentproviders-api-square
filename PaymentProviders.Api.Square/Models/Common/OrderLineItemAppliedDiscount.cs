using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents an applied portion of a discount to a line item in an order. Order scoped discounts have automatically applied discounts present for each line item. Line-item scoped discounts must have applied discounts added manually for any applicable line items. The corresponding applied money is automatically computed based on participating line items.</summary>
public class OrderLineItemAppliedDiscount
{
    /// <summary>A unique ID that identifies the applied discount only within this order.</summary>
    [JsonProperty("uid")]
    public string? Uid { get; set; }

    /// <summary>The <c>uid</c> of the discount that the applied discount represents. It must reference a discount present in the <c>order.discounts</c> field. This field is immutable. To change which discounts apply to a line item, you must delete the discount and re-add it as a new <c>OrderLineItemAppliedDiscount</c>.</summary>
    [JsonProperty("discount_uid")]
    public string? DiscountUid { get; set; }

    /// <summary>The amount of money applied by the discount to the line item.</summary>
    [JsonProperty("applied_money")]
    public Money? AppliedMoney { get; set; }
}
