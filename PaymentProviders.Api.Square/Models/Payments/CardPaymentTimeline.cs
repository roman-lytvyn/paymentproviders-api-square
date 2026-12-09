using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>The timeline for card payments.</summary>
public class CardPaymentTimeline
{
    /// <summary>The timestamp when the payment was authorized, in RFC 3339 format.</summary>
    [JsonProperty("authorized_at")]
    public string? AuthorizedAt { get; set; }

    /// <summary>The timestamp when the payment was captured, in RFC 3339 format.</summary>
    [JsonProperty("captured_at")]
    public string? CapturedAt { get; set; }

    /// <summary>The timestamp when the payment was voided, in RFC 3339 format.</summary>
    [JsonProperty("voided_at")]
    public string? VoidedAt { get; set; }
}
