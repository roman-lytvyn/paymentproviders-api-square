using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a RetrieveMerchantCustomAttribute response. Either <c>custom_attribute_definition</c> or <c>errors</c> is present in the response.</summary>
public class RetrieveMerchantCustomAttributeResponse
{
    /// <summary>The retrieved custom attribute. If <c>with_definition</c> was set to <c>true</c> in the request, the custom attribute definition is returned in the <c>definition</c> field.</summary>
    [JsonProperty("custom_attribute")]
    public CustomAttribute? CustomAttribute { get; set; }

    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
