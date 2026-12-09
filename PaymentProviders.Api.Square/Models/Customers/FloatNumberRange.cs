using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Specifies a decimal number range.</summary>
public class FloatNumberRange
{
    /// <summary>A decimal value indicating where the range starts.</summary>
    [JsonProperty("start_at")]
    public string? StartAt { get; set; }

    /// <summary>A decimal value indicating where the range ends.</summary>
    [JsonProperty("end_at")]
    public string? EndAt { get; set; }
}
