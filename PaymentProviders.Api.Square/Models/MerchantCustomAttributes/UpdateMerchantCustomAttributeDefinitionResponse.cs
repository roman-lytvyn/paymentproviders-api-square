using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents an UpdateMerchantCustomAttributeDefinition response. Either <c>custom_attribute_definition</c> or <c>errors</c> is present in the response.</summary>
public class UpdateMerchantCustomAttributeDefinitionResponse
{
    /// <summary>The updated custom attribute definition.</summary>
    [JsonProperty("custom_attribute_definition")]
    public CustomAttributeDefinition? CustomAttributeDefinition { get; set; }

    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
