using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines the fields that are included in the response body of a request to the <c>CreateOrder</c> endpoint. Either <c>errors</c> or <c>order</c> is present in a given response, but never both.</summary>
public class CreateOrderResponse
{
    /// <summary>The newly created order.</summary>
    [JsonProperty("order")]
    public Order? Order { get; set; }

    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
