using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines the response returned by UpdatePayment.</summary>
public class UpdatePaymentResponse
{
    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The updated payment.</summary>
    [JsonProperty("payment")]
    public Payment? Payment { get; set; }
}
