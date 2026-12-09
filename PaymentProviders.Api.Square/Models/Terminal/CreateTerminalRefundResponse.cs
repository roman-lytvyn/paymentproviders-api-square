using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class CreateTerminalRefundResponse
{
    /// <summary>Information about errors encountered during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The created <c>TerminalRefund</c>.</summary>
    [JsonProperty("refund")]
    public TerminalRefund? Refund { get; set; }
}
