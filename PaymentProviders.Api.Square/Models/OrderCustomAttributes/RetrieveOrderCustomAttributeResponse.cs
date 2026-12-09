using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a response from getting an order custom attribute.</summary>
public class RetrieveOrderCustomAttributeResponse
{
    /// <summary>The retrieved custom attribute. If <c>with_definition</c> was set to <c>true</c> in the request, the custom attribute definition is returned in the `definition field.</summary>
    [JsonProperty("custom_attribute")]
    public CustomAttribute? CustomAttribute { get; set; }

    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
