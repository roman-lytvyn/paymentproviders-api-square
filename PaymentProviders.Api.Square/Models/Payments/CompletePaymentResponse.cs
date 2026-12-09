using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines the response returned byCompletePayment.</summary>
public class CompletePaymentResponse
{
    /// <summary>Information about errors encountered during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The successfully completed payment.</summary>
    [JsonProperty("payment")]
    public Payment? Payment { get; set; }
}
