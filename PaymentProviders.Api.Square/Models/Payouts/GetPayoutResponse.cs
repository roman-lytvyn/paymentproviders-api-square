using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class GetPayoutResponse
{
    /// <summary>The requested payout.</summary>
    [JsonProperty("payout")]
    public Payout? Payout { get; set; }

    /// <summary>Information about errors encountered during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
