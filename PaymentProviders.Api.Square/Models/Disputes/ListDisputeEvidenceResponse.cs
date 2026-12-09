using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines the fields in a <c>ListDisputeEvidence</c> response.</summary>
public class ListDisputeEvidenceResponse
{
    /// <summary>The list of evidence previously uploaded to the specified dispute.</summary>
    [JsonProperty("evidence")]
    public List<DisputeEvidence>? Evidence { get; set; }

    /// <summary>Information about errors encountered during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The pagination cursor to be used in a subsequent request. If unset, this is the final response. For more information, see Pagination.</summary>
    [JsonProperty("cursor")]
    public string? Cursor { get; set; }
}
