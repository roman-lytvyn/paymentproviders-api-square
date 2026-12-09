using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class DeviceComponentDetailsBatteryDetails
{
    /// <summary>The battery charge percentage as displayed on the device.</summary>
    [JsonProperty("visible_percent")]
    public long? VisiblePercent { get; set; }

    /// <summary>The status of external_power. See ExternalPower for possible values</summary>
    /// <seealso cref="DeviceComponentDetailsExternalPower"/>
    [JsonProperty("external_power")]
    public string? ExternalPower { get; set; }
}
