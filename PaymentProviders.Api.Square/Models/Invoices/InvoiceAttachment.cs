using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a file attached to an invoice.</summary>
public class InvoiceAttachment
{
    /// <summary>The Square-assigned ID of the attachment.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The file name of the attachment, which is displayed on the invoice.</summary>
    [JsonProperty("filename")]
    public string? Filename { get; set; }

    /// <summary>The description of the attachment, which is displayed on the invoice. This field maps to the seller-defined Message field.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>The file size of the attachment in bytes.</summary>
    [JsonProperty("filesize")]
    public long? Filesize { get; set; }

    /// <summary>The MD5 hash that was generated from the file contents.</summary>
    [JsonProperty("hash")]
    public string? Hash { get; set; }

    /// <summary>The mime type of the attachment. The following mime types are supported: image/gif, image/jpeg, image/png, image/tiff, image/bmp, application/pdf.</summary>
    [JsonProperty("mime_type")]
    public string? MimeType { get; set; }

    /// <summary>The timestamp when the attachment was uploaded, in RFC 3339 format.</summary>
    [JsonProperty("uploaded_at")]
    public string? UploadedAt { get; set; }
}
