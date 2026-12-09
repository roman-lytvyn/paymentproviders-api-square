using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines the response returned by CancelPayment.</summary>
public class CancelPaymentResponse
{
    /// <summary>Information about errors encountered during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The successfully canceled <c>Payment</c> object.</summary>
    [JsonProperty("payment")]
    public Payment? Payment { get; set; }
}
