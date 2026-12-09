using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>A value qualified by unit of measure.</summary>
public class DeviceComponentDetailsMeasurement
{
    /// <summary>Value of measure.</summary>
    [JsonProperty("value")]
    public long? Value { get; set; }
}
