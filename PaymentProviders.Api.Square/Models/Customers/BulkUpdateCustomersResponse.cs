using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines the fields included in the response body from the BulkUpdateCustomers endpoint.</summary>
public class BulkUpdateCustomersResponse
{
    /// <summary>A map of responses that correspond to individual update requests, represented by key-value pairs. Each key is the customer ID that was specified for an update request and each value is the corresponding response. If the request succeeds, the value is the updated customer profile. If the request fails, the value contains any errors that occurred during the request.</summary>
    [JsonProperty("responses")]
    public Dictionary<string, UpdateCustomerResponse>? Responses { get; set; }

    /// <summary>Any top-level errors that prevented the bulk operation from running.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
