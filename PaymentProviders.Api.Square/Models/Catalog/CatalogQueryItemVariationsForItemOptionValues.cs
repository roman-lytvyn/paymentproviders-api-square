using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>The query filter to return the item variations containing the specified item option value IDs.</summary>
public class CatalogQueryItemVariationsForItemOptionValues
{
    /// <summary>A set of <c>CatalogItemOptionValue</c> IDs to be used to find associated <c>CatalogItemVariation</c>s. All ItemVariations that contain all of the given Item Option Values (in any order) will be returned.</summary>
    [JsonProperty("item_option_value_ids")]
    public List<string>? ItemOptionValueIds { get; set; }
}
