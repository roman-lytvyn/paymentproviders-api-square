using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines the body parameters that can be included in requests to the BulkRetrieveCustomers endpoint.</summary>
public class BulkRetrieveCustomersRequest
{
    /// <summary>The IDs of the customer profiles to retrieve.</summary>
    [JsonProperty("customer_ids")]
    public List<string>? CustomerIds { get; set; }
}
