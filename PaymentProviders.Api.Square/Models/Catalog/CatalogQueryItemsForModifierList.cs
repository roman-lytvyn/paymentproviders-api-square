using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>The query filter to return the items containing the specified modifier list IDs.</summary>
public class CatalogQueryItemsForModifierList
{
    /// <summary>A set of <c>CatalogModifierList</c> IDs to be used to find associated <c>CatalogItem</c>s.</summary>
    [JsonProperty("modifier_list_ids")]
    public List<string>? ModifierListIds { get; set; }
}
