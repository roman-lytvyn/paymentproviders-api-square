using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class DeviceComponentDetailsCardReaderDetails
{
    /// <summary>The version of the card reader.</summary>
    [JsonProperty("version")]
    public string? Version { get; set; }
}
