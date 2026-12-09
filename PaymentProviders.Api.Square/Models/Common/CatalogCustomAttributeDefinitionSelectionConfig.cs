using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Configuration associated with <c>SELECTION</c>-type custom attribute definitions.</summary>
public class CatalogCustomAttributeDefinitionSelectionConfig
{
    /// <summary>The maximum number of selections that can be set. The maximum value for this attribute is 100. The default value is 1. The value can be modified, but changing the value will not affect existing custom attribute values on objects. Clients need to handle custom attributes with more selected values than allowed by this limit.</summary>
    [JsonProperty("max_allowed_selections")]
    public long? MaxAllowedSelections { get; set; }

    /// <summary>The set of valid <c>CatalogCustomAttributeSelections</c>. Up to a maximum of 100 selections can be defined. Can be modified.</summary>
    [JsonProperty("allowed_selections")]
    public List<CatalogCustomAttributeDefinitionSelectionConfigCustomAttributeSelection>? AllowedSelections { get; set; }
}
