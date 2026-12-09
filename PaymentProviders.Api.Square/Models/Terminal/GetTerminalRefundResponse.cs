using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class GetTerminalRefundResponse
{
    /// <summary>Information about errors encountered during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The requested <c>Refund</c>.</summary>
    [JsonProperty("refund")]
    public TerminalRefund? Refund { get; set; }
}
