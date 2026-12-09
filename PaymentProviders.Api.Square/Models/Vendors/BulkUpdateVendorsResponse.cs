using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents an output from a call to BulkUpdateVendors.</summary>
public class BulkUpdateVendorsResponse
{
    /// <summary>Errors encountered when the request fails.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>A set of UpdateVendorResponse objects encapsulating successfully created Vendor objects or error responses for failed attempts. The set is represented by a collection of <c>Vendor</c>-ID/<c>UpdateVendorResponse</c>-object or <c>Vendor</c>-ID/error-object pairs.</summary>
    [JsonProperty("responses")]
    public Dictionary<string, UpdateVendorResponse>? Responses { get; set; }
}
