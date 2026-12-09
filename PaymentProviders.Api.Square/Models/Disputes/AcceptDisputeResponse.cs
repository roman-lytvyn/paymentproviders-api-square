using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines the fields in an <c>AcceptDispute</c> response.</summary>
public class AcceptDisputeResponse
{
    /// <summary>Information about errors encountered during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>Details about the accepted dispute.</summary>
    [JsonProperty("dispute")]
    public Dispute? Dispute { get; set; }
}
