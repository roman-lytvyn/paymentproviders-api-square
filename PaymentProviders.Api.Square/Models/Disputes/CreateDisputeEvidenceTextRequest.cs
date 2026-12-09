using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines the parameters for a <c>CreateDisputeEvidenceText</c> request.</summary>
public class CreateDisputeEvidenceTextRequest
{
    /// <summary>A unique key identifying the request. For more information, see Idempotency.</summary>
    [JsonProperty("idempotency_key")]
    public string? IdempotencyKey { get; set; }

    /// <summary>The type of evidence you are uploading. See DisputeEvidenceType for possible values</summary>
    /// <seealso cref="DisputeEvidenceType"/>
    [JsonProperty("evidence_type")]
    public string? EvidenceType { get; set; }

    /// <summary>The evidence string.</summary>
    [JsonProperty("evidence_text")]
    public string? EvidenceText { get; set; }
}
