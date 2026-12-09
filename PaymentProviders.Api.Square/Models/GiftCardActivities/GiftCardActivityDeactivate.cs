using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents details about a <c>DEACTIVATE</c> gift card activity type.</summary>
public class GiftCardActivityDeactivate
{
    /// <summary>The reason the gift card was deactivated. See Reason for possible values</summary>
    /// <seealso cref="GiftCardActivityDeactivateReason"/>
    [JsonProperty("reason")]
    public string? Reason { get; set; }
}
