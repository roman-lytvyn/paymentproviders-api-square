using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>The query filter to return the items containing the specified item option IDs.</summary>
public class CatalogQueryItemsForItemOptions
{
    /// <summary>A set of <c>CatalogItemOption</c> IDs to be used to find associated <c>CatalogItem</c>s. All Items that contain all of the given Item Options (in any order) will be returned.</summary>
    [JsonProperty("item_option_ids")]
    public List<string>? ItemOptionIds { get; set; }
}
