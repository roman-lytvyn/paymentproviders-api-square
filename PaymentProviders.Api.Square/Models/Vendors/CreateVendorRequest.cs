using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents an input to a call to CreateVendor.</summary>
public class CreateVendorRequest
{
    /// <summary>A client-supplied, universally unique identifier (UUID) to make this CreateVendor call idempotent. See Idempotency in the API Development 101 section for more information.</summary>
    [JsonProperty("idempotency_key")]
    public string? IdempotencyKey { get; set; }

    /// <summary>The requested Vendor to be created.</summary>
    [JsonProperty("vendor")]
    public Vendor? Vendor { get; set; }
}
