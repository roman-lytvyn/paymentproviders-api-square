using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Related resources of the response <c>CatalogObject</c>s requested using <c>IncludeOptions</c></summary>
public class IncludedResources
{
    /// <summary>Nested <c>CatalogModifierList</c>s as requested via <c>INCLUDE_NESTED_MODIFIERS</c>.</summary>
    [JsonProperty("nested_modifiers")]
    public List<CatalogObject>? NestedModifiers { get; set; }

    /// <summary>Ancestor <c>CatalogModifierList</c>s as requested via INCLUDE_ANCESTOR_MODIFIERS</summary>
    [JsonProperty("ancestor_modifiers")]
    public List<CatalogObject>? AncestorModifiers { get; set; }
}
