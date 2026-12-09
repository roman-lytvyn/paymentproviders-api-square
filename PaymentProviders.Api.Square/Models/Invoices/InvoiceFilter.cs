using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Describes query filters to apply.</summary>
public class InvoiceFilter
{
    /// <summary>Limits the search to the specified locations. A location is required. In the current implementation, only one location can be specified.</summary>
    [JsonProperty("location_ids")]
    public List<string>? LocationIds { get; set; }

    /// <summary>Limits the search to the specified customers, within the specified locations. Specifying a customer is optional. In the current implementation, a maximum of one customer can be specified.</summary>
    [JsonProperty("customer_ids")]
    public List<string>? CustomerIds { get; set; }
}
