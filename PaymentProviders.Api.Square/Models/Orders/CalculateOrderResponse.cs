using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class CalculateOrderResponse
{
    /// <summary>The calculated version of the order provided in the request.</summary>
    [JsonProperty("order")]
    public Order? Order { get; set; }

    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
