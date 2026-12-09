using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a supplier to a seller.</summary>
public class Vendor
{
    /// <summary>A unique Square-generated ID for the Vendor. This field is required when attempting to update a Vendor.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>An RFC 3339-formatted timestamp that indicates when the Vendor was created.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>An RFC 3339-formatted timestamp that indicates when the Vendor was last updated.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }

    /// <summary>The name of the Vendor. This field is required when attempting to create or update a Vendor.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The address of the Vendor.</summary>
    [JsonProperty("address")]
    public Address? Address { get; set; }

    /// <summary>The contacts of the Vendor.</summary>
    [JsonProperty("contacts")]
    public List<VendorContact>? Contacts { get; set; }

    /// <summary>The account number of the Vendor.</summary>
    [JsonProperty("account_number")]
    public string? AccountNumber { get; set; }

    /// <summary>A note detailing information about the Vendor.</summary>
    [JsonProperty("note")]
    public string? Note { get; set; }

    /// <summary>The version of the Vendor.</summary>
    [JsonProperty("version")]
    public long? Version { get; set; }

    /// <summary>The status of the Vendor. See Status for possible values</summary>
    /// <seealso cref="VendorStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }
}
