using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines the body parameters that can be included in requests to the BulkUpdateCustomers endpoint.</summary>
public class BulkUpdateCustomersRequest
{
    /// <summary>A map of 1 to 100 individual update requests, represented by <c>customer ID: { customer data }</c> key-value pairs. Each key is the ID of the customer profile to update. To update a customer profile that was created by merging existing profiles, provide the ID of the newly created profile. Each value contains the updated customer data. Only new or changed fields are required. To add or update a field, specify the new value. To remove a field, specify <c>null</c>.</summary>
    [JsonProperty("customers")]
    public Dictionary<string, BulkUpdateCustomerData>? Customers { get; set; }
}
