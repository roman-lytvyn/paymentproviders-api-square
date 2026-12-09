using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a set of points for a loyalty account that are scheduled to expire on a specific date.</summary>
public class LoyaltyAccountExpiringPointDeadline
{
    /// <summary>The number of points scheduled to expire at the <c>expires_at</c> timestamp.</summary>
    [JsonProperty("points")]
    public long? Points { get; set; }

    /// <summary>The timestamp of when the points are scheduled to expire, in RFC 3339 format.</summary>
    [JsonProperty("expires_at")]
    public string? ExpiresAt { get; set; }
}
