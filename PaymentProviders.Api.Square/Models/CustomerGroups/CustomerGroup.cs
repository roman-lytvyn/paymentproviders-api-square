using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a group of customer profiles. Customer groups can be created, be modified, and have their membership defined using the Customers API or within the Customer Directory in the Square Seller Dashboard or Point of Sale.</summary>
public class CustomerGroup
{
    /// <summary>A unique Square-generated ID for the customer group.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The name of the customer group.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The timestamp when the customer group was created, in RFC 3339 format.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>The timestamp when the customer group was last updated, in RFC 3339 format.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }
}
