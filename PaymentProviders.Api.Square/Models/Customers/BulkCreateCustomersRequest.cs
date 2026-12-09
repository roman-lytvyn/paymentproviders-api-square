using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines the body parameters that can be included in requests to the BulkCreateCustomers endpoint.</summary>
public class BulkCreateCustomersRequest
{
    /// <summary>A map of 1 to 100 individual create requests, represented by <c>idempotency key: { customer data }</c> key-value pairs. Each key is an idempotency key that uniquely identifies the create request. Each value contains the customer data used to create the customer profile.</summary>
    [JsonProperty("customers")]
    public Dictionary<string, BulkCreateCustomerData>? Customers { get; set; }
}
