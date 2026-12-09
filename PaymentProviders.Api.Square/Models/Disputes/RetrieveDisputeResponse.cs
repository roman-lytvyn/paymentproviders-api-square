using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines fields in a <c>RetrieveDispute</c> response.</summary>
public class RetrieveDisputeResponse
{
    /// <summary>Information about errors encountered during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>Details about the requested <c>Dispute</c>.</summary>
    [JsonProperty("dispute")]
    public Dispute? Dispute { get; set; }
}
