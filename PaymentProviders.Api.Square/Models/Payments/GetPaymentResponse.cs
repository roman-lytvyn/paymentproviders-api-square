using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines the response returned by GetPayment.</summary>
public class GetPaymentResponse
{
    /// <summary>Information about errors encountered during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The requested <c>Payment</c>.</summary>
    [JsonProperty("payment")]
    public Payment? Payment { get; set; }
}
