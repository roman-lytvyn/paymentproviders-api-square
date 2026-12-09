using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents details about an <c>ADJUST_DECREMENT</c> gift card activity type.</summary>
public class GiftCardActivityAdjustDecrement
{
    /// <summary>The amount deducted from the gift card balance. This value is a positive integer.</summary>
    [JsonProperty("amount_money")]
    public Money? AmountMoney { get; set; }

    /// <summary>The reason the gift card balance was adjusted. See Reason for possible values</summary>
    /// <seealso cref="GiftCardActivityAdjustDecrementReason"/>
    [JsonProperty("reason")]
    public string? Reason { get; set; }
}
