using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines the fields that are included in the response body of a request to the UpdateCustomer or BulkUpdateCustomers endpoint. Either <c>errors</c> or <c>customer</c> is present in a given response (never both).</summary>
public class UpdateCustomerResponse
{
    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The updated customer.</summary>
    [JsonProperty("customer")]
    public Customer? Customer { get; set; }
}
