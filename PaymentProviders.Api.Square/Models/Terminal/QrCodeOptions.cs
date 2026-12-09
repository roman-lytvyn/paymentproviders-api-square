using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Fields to describe the action that displays QR-Codes.</summary>
public class QrCodeOptions
{
    /// <summary>The title text to display in the QR code flow on the Terminal.</summary>
    [JsonProperty("title")]
    public string? Title { get; set; }

    /// <summary>The body text to display in the QR code flow on the Terminal.</summary>
    [JsonProperty("body")]
    public string? Body { get; set; }

    /// <summary>The text representation of the data to show in the QR code as UTF8-encoded data.</summary>
    [JsonProperty("barcode_contents")]
    public string? BarcodeContents { get; set; }
}
