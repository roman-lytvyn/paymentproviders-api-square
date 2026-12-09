using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Query to find <c>CatalogModifier</c> objects that reference a given <c>CatalogModifierList</c> in their <c>child_modifier_list_ids</c> field.</summary>
public class CatalogQueryModifiersForChildList
{
    /// <summary>The <c>CatalogModifierList</c> IDs to find parent <c>CatalogModifier</c>s for. Returns <c>CatalogModifier</c> objects where <c>child_modifier_list_ids</c> contains any of these IDs.</summary>
    [JsonProperty("child_modifier_list_ids")]
    public List<string>? ChildModifierListIds { get; set; }
}
