using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class RetrieveOrderResponse
{
    /// <summary>The requested order.</summary>
    [JsonProperty("order")]
    public Order? Order { get; set; }

    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
