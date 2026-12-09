using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a response from updating an order custom attribute definition.</summary>
public class UpdateOrderCustomAttributeDefinitionResponse
{
    /// <summary>The updated order custom attribute definition.</summary>
    [JsonProperty("custom_attribute_definition")]
    public CustomAttributeDefinition? CustomAttributeDefinition { get; set; }

    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
