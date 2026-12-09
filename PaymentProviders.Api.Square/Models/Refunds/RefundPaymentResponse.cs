using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines the response returned by RefundPayment. If there are errors processing the request, the <c>refund</c> field might not be present, or it might be present with a status of <c>FAILED</c>.</summary>
public class RefundPaymentResponse
{
    /// <summary>Information about errors encountered during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The successfully created <c>PaymentRefund</c>.</summary>
    [JsonProperty("refund")]
    public PaymentRefund? Refund { get; set; }
}
