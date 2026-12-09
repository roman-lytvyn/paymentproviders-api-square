using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents an input to a call to UpdateVendor.</summary>
public class UpdateVendorRequest
{
    /// <summary>A client-supplied, universally unique identifier (UUID) for the request. See Idempotency in the API Development 101 section for more information.</summary>
    [JsonProperty("idempotency_key")]
    public string? IdempotencyKey { get; set; }

    /// <summary>The specified Vendor to be updated.</summary>
    [JsonProperty("vendor")]
    public Vendor? Vendor { get; set; }

    /// <summary>The ID of the vendor to update.</summary>
    [JsonProperty("vendor_id")]
    public string? VendorId { get; set; }
}
