using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines the response returned by GetRefund. Note: If there are errors processing the request, the refund field might not be present or it might be present in a FAILED state.</summary>
public class GetPaymentRefundResponse
{
    /// <summary>Information about errors encountered during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The requested <c>PaymentRefund</c>.</summary>
    [JsonProperty("refund")]
    public PaymentRefund? Refund { get; set; }
}
