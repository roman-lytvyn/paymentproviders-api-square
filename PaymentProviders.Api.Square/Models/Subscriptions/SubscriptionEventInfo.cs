using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Provides information about the subscription event.</summary>
public class SubscriptionEventInfo
{
    /// <summary>A human-readable explanation for the event.</summary>
    [JsonProperty("detail")]
    public string? Detail { get; set; }

    /// <summary>An info code indicating the subscription event that occurred. See InfoCode for possible values</summary>
    /// <seealso cref="SubscriptionEventInfoCode"/>
    [JsonProperty("code")]
    public string? Code { get; set; }
}
