using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents an individual delete response in a BulkDeleteLocationCustomAttributes request.</summary>
public class BulkDeleteLocationCustomAttributesResponseLocationCustomAttributeDeleteResponse
{
    /// <summary>The ID of the location associated with the custom attribute.</summary>
    [JsonProperty("location_id")]
    public string? LocationId { get; set; }

    /// <summary>Errors that occurred while processing the individual LocationCustomAttributeDeleteRequest request</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
