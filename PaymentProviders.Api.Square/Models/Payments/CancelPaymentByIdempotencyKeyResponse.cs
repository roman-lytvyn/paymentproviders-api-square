using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines the response returned by CancelPaymentByIdempotencyKey. On success, <c>errors</c> is empty.</summary>
public class CancelPaymentByIdempotencyKeyResponse
{
    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
