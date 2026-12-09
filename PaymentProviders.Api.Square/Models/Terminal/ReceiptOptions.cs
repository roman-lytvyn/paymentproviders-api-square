using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Describes receipt action fields.</summary>
public class ReceiptOptions
{
    /// <summary>The reference to the Square payment ID for the receipt.</summary>
    [JsonProperty("payment_id")]
    public string? PaymentId { get; set; }

    /// <summary>Instructs the device to print the receipt without displaying the receipt selection screen. Requires <c>printer_enabled</c> set to true. Defaults to false.</summary>
    [JsonProperty("print_only")]
    public bool? PrintOnly { get; set; }

    /// <summary>Identify the receipt as a reprint rather than an original receipt. Defaults to false.</summary>
    [JsonProperty("is_duplicate")]
    public bool? IsDuplicate { get; set; }
}
