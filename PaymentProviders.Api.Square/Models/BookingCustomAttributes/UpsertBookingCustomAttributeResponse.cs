using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents an UpsertBookingCustomAttribute response. Either <c>custom_attribute_definition</c> or <c>errors</c> is present in the response.</summary>
public class UpsertBookingCustomAttributeResponse
{
    /// <summary>The new or updated custom attribute.</summary>
    [JsonProperty("custom_attribute")]
    public CustomAttribute? CustomAttribute { get; set; }

    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
