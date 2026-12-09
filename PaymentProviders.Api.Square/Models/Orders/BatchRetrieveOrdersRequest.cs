using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines the fields that are included in requests to the <c>BatchRetrieveOrders</c> endpoint.</summary>
public class BatchRetrieveOrdersRequest
{
    /// <summary>The ID of the location for these orders. This field is optional: omit it to retrieve orders within the scope of the current authorization's merchant ID.</summary>
    [JsonProperty("location_id")]
    public string? LocationId { get; set; }

    /// <summary>The IDs of the orders to retrieve. A maximum of 100 orders can be retrieved per request.</summary>
    [JsonProperty("order_ids")]
    public List<string>? OrderIds { get; set; }
}
