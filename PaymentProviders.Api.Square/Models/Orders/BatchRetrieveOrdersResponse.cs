using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines the fields that are included in the response body of a request to the <c>BatchRetrieveOrders</c> endpoint.</summary>
public class BatchRetrieveOrdersResponse
{
    /// <summary>The requested orders. This will omit any requested orders that do not exist.</summary>
    [JsonProperty("orders")]
    public List<Order>? Orders { get; set; }

    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
