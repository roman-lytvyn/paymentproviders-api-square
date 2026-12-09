using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines the parameters for a <c>CreateDisputeEvidenceFile</c> request.</summary>
public class CreateDisputeEvidenceFileRequest
{
    /// <summary>A unique key identifying the request. For more information, see Idempotency.</summary>
    [JsonProperty("idempotency_key")]
    public string? IdempotencyKey { get; set; }

    /// <summary>The type of evidence you are uploading. See DisputeEvidenceType for possible values</summary>
    /// <seealso cref="DisputeEvidenceType"/>
    [JsonProperty("evidence_type")]
    public string? EvidenceType { get; set; }

    /// <summary>The MIME type of the uploaded file. The type can be image/heic, image/heif, image/jpeg, application/pdf, image/png, or image/tiff.</summary>
    [JsonProperty("content_type")]
    public string? ContentType { get; set; }
}
