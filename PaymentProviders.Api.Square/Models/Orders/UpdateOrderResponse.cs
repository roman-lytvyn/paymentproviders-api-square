using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines the fields that are included in the response body of a request to the UpdateOrder endpoint.</summary>
public class UpdateOrderResponse
{
    /// <summary>The updated order.</summary>
    [JsonProperty("order")]
    public Order? Order { get; set; }

    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
