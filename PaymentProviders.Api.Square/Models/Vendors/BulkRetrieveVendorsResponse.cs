using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents an output from a call to BulkRetrieveVendors.</summary>
public class BulkRetrieveVendorsResponse
{
    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The set of RetrieveVendorResponse objects encapsulating successfully retrieved Vendor objects or error responses for failed attempts. The set is represented by a collection of <c>Vendor</c>-ID/<c>Vendor</c>-object or <c>Vendor</c>-ID/error-object pairs.</summary>
    [JsonProperty("responses")]
    public Dictionary<string, RetrieveVendorResponse>? Responses { get; set; }
}
