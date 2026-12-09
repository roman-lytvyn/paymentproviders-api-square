using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines the fields that are included in the response body of a request to the CreateCustomer or BulkCreateCustomers endpoint. Either <c>errors</c> or <c>customer</c> is present in a given response (never both).</summary>
public class CreateCustomerResponse
{
    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The created customer.</summary>
    [JsonProperty("customer")]
    public Customer? Customer { get; set; }
}
