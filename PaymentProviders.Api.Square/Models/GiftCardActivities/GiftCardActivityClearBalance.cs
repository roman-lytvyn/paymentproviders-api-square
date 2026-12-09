using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents details about a <c>CLEAR_BALANCE</c> gift card activity type.</summary>
public class GiftCardActivityClearBalance
{
    /// <summary>The reason the gift card balance was cleared. See Reason for possible values</summary>
    /// <seealso cref="GiftCardActivityClearBalanceReason"/>
    [JsonProperty("reason")]
    public string? Reason { get; set; }
}
