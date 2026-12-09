using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class UpdateItemModifierListsRequest
{
    /// <summary>The IDs of the catalog items associated with the CatalogModifierList objects being updated.</summary>
    [JsonProperty("item_ids")]
    public List<string>? ItemIds { get; set; }

    /// <summary>The IDs of the CatalogModifierList objects to enable for the CatalogItem. At least one of <c>modifier_lists_to_enable</c> or <c>modifier_lists_to_disable</c> must be specified.</summary>
    [JsonProperty("modifier_lists_to_enable")]
    public List<string>? ModifierListsToEnable { get; set; }

    /// <summary>The IDs of the CatalogModifierList objects to disable for the CatalogItem. At least one of <c>modifier_lists_to_enable</c> or <c>modifier_lists_to_disable</c> must be specified.</summary>
    [JsonProperty("modifier_lists_to_disable")]
    public List<string>? ModifierListsToDisable { get; set; }
}
