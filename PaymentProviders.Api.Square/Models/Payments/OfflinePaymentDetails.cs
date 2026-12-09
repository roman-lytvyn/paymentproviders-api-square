using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Details specific to offline payments.</summary>
public class OfflinePaymentDetails
{
    /// <summary>The client-side timestamp of when the offline payment was created, in RFC 3339 format.</summary>
    [JsonProperty("client_created_at")]
    public string? ClientCreatedAt { get; set; }
}
