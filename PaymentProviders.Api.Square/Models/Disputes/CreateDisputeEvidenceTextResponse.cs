using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines the fields in a <c>CreateDisputeEvidenceText</c> response.</summary>
public class CreateDisputeEvidenceTextResponse
{
    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The newly uploaded dispute evidence metadata.</summary>
    [JsonProperty("evidence")]
    public DisputeEvidence? Evidence { get; set; }
}
