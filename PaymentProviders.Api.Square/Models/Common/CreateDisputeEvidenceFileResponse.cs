using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines the fields in a <c>CreateDisputeEvidenceFile</c> response.</summary>
public class CreateDisputeEvidenceFileResponse
{
    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The metadata of the newly uploaded dispute evidence.</summary>
    [JsonProperty("evidence")]
    public DisputeEvidence? Evidence { get; set; }
}
