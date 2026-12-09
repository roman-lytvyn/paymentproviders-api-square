using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>An enumerated value that can link a <c>CatalogItemVariation</c> to an item option as one of its item option values.</summary>
public class CatalogItemOptionValue
{
    /// <summary>Unique ID of the associated item option.</summary>
    [JsonProperty("item_option_id")]
    public string? ItemOptionId { get; set; }

    /// <summary>Name of this item option value. This is a searchable attribute for use in applicable query filters.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>A human-readable description for the option value. This is a searchable attribute for use in applicable query filters.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>The HTML-supported hex color for the item option (e.g., "#ff8d4e85"). Only displayed if <c>show_colors</c> is enabled on the parent <c>ItemOption</c>. When left unset, <c>color</c> defaults to white ("#ffffff") when <c>show_colors</c> is enabled on the parent <c>ItemOption</c>.</summary>
    [JsonProperty("color")]
    public string? Color { get; set; }

    /// <summary>Determines where this option value appears in a list of option values.</summary>
    [JsonProperty("ordinal")]
    public long? Ordinal { get; set; }
}
