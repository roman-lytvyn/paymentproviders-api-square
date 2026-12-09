using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>A node in the path from a retrieved category to its root node.</summary>
public class CategoryPathToRootNode
{
    /// <summary>The category's ID.</summary>
    [JsonProperty("category_id")]
    public string? CategoryId { get; set; }

    /// <summary>The category's name.</summary>
    [JsonProperty("category_name")]
    public string? CategoryName { get; set; }
}
