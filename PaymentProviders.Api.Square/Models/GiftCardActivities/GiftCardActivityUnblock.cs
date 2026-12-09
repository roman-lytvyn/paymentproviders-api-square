using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents details about an <c>UNBLOCK</c> gift card activity type.</summary>
public class GiftCardActivityUnblock
{
    /// <summary>The reason the gift card was unblocked. See Reason for possible values</summary>
    [JsonProperty("reason")]
    public string? Reason { get; set; }
}
