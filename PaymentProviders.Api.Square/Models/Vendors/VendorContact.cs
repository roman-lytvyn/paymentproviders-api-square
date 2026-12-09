using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a contact of a Vendor.</summary>
public class VendorContact
{
    /// <summary>A unique Square-generated ID for the VendorContact. This field is required when attempting to update a VendorContact.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The name of the VendorContact. This field is required when attempting to create a Vendor.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The email address of the VendorContact.</summary>
    [JsonProperty("email_address")]
    public string? EmailAddress { get; set; }

    /// <summary>The phone number of the VendorContact.</summary>
    [JsonProperty("phone_number")]
    public string? PhoneNumber { get; set; }

    /// <summary>The state of the VendorContact.</summary>
    [JsonProperty("removed")]
    public bool? Removed { get; set; }

    /// <summary>The ordinal of the VendorContact.</summary>
    [JsonProperty("ordinal")]
    public long? Ordinal { get; set; }
}
