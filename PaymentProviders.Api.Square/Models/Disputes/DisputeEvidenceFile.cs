using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>A file to be uploaded as dispute evidence.</summary>
public class DisputeEvidenceFile
{
    /// <summary>The file name including the file extension. For example: "receipt.tiff".</summary>
    [JsonProperty("filename")]
    public string? Filename { get; set; }

    /// <summary>Dispute evidence files must be application/pdf, image/heic, image/heif, image/jpeg, image/png, or image/tiff formats.</summary>
    [JsonProperty("filetype")]
    public string? Filetype { get; set; }
}
