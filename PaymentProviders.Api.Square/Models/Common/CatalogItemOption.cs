using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>A group of variations for a <c>CatalogItem</c>.</summary>
public class CatalogItemOption
{
    /// <summary>The item option's display name for the seller. Must be unique across all item options. This is a searchable attribute for use in applicable query filters.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The item option's display name for the customer. This is a searchable attribute for use in applicable query filters.</summary>
    [JsonProperty("display_name")]
    public string? DisplayName { get; set; }

    /// <summary>The item option's human-readable description. Displayed in the Square Point of Sale app for the seller and in the Online Store or on receipts for the buyer. This is a searchable attribute for use in applicable query filters.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>If true, display colors for entries in <c>values</c> when present.</summary>
    [JsonProperty("show_colors")]
    public bool? ShowColors { get; set; }

    /// <summary>A list of CatalogObjects containing the <c>CatalogItemOptionValue</c>s for this item.</summary>
    [JsonProperty("values")]
    public List<CatalogObject>? Values { get; set; }
}
