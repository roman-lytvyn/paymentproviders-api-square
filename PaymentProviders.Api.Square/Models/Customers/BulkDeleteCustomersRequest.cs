using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines the body parameters that can be included in requests to the BulkDeleteCustomers endpoint.</summary>
public class BulkDeleteCustomersRequest
{
    /// <summary>The IDs of the customer profiles to delete.</summary>
    [JsonProperty("customer_ids")]
    public List<string>? CustomerIds { get; set; }
}
