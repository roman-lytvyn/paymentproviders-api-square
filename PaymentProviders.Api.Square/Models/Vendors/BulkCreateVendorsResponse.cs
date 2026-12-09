using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents an output from a call to BulkCreateVendors.</summary>
public class BulkCreateVendorsResponse
{
    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>A set of CreateVendorResponse objects encapsulating successfully created Vendor objects or error responses for failed attempts. The set is represented by a collection of idempotency-key/<c>Vendor</c>-object or idempotency-key/error-object pairs. The idempotency keys correspond to those specified in the input.</summary>
    [JsonProperty("responses")]
    public Dictionary<string, CreateVendorResponse>? Responses { get; set; }
}
