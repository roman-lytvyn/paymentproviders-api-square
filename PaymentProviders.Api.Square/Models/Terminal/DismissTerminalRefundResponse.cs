using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class DismissTerminalRefundResponse
{
    /// <summary>Information on errors encountered during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>Current state of the refund to be dismissed.</summary>
    [JsonProperty("refund")]
    public TerminalRefund? Refund { get; set; }
}
