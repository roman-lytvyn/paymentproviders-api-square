using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines the response returned by CreatePayment. If there are errors processing the request, the <c>payment</c> field might not be present, or it might be present with a status of <c>FAILED</c>.</summary>
public class CreatePaymentResponse
{
    /// <summary>Information about errors encountered during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The newly created payment.</summary>
    [JsonProperty("payment")]
    public Payment? Payment { get; set; }
}
