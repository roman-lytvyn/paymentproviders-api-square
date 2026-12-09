using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents details about a <c>BLOCK</c> gift card activity type.</summary>
public class GiftCardActivityBlock
{
    /// <summary>The reason the gift card was blocked. See Reason for possible values</summary>
    [JsonProperty("reason")]
    public string? Reason { get; set; }
}
