using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines the fields in a <c>RetrieveDisputeEvidence</c> response.</summary>
public class RetrieveDisputeEvidenceResponse
{
    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>Metadata about the dispute evidence file.</summary>
    [JsonProperty("evidence")]
    public DisputeEvidence? Evidence { get; set; }
}
