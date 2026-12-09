using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines the fields in a <c>SubmitEvidence</c> response.</summary>
public class SubmitEvidenceResponse
{
    /// <summary>Information about errors encountered during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The <c>Dispute</c> for which evidence was submitted.</summary>
    [JsonProperty("dispute")]
    public Dispute? Dispute { get; set; }
}
