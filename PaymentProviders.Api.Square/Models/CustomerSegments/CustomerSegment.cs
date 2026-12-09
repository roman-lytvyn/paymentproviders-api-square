using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a group of customer profiles that match one or more predefined filter criteria. Segments (also known as Smart Groups) are defined and created within the Customer Directory in the Square Seller Dashboard or Point of Sale.</summary>
public class CustomerSegment
{
    /// <summary>A unique Square-generated ID for the segment.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The name of the segment.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The timestamp when the segment was created, in RFC 3339 format.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>The timestamp when the segment was last updated, in RFC 3339 format.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }
}
