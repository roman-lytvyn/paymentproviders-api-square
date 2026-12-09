using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class DisputeEvidence
{
    /// <summary>The Square-generated ID of the evidence.</summary>
    [JsonProperty("evidence_id")]
    public string? EvidenceId { get; set; }

    /// <summary>The Square-generated ID of the evidence.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The ID of the dispute the evidence is associated with.</summary>
    [JsonProperty("dispute_id")]
    public string? DisputeId { get; set; }

    /// <summary>Image, PDF, TXT</summary>
    [JsonProperty("evidence_file")]
    public DisputeEvidenceFile? EvidenceFile { get; set; }

    /// <summary>Raw text</summary>
    [JsonProperty("evidence_text")]
    public string? EvidenceText { get; set; }

    /// <summary>The time when the evidence was uploaded, in RFC 3339 format.</summary>
    [JsonProperty("uploaded_at")]
    public string? UploadedAt { get; set; }

    /// <summary>The type of the evidence. See DisputeEvidenceType for possible values</summary>
    /// <seealso cref="DisputeEvidenceType"/>
    [JsonProperty("evidence_type")]
    public string? EvidenceType { get; set; }
}
