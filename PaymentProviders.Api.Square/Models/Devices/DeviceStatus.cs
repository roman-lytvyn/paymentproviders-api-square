using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class DeviceStatus
{
    /// <summary>Category of the device status. See Category for possible values</summary>
    /// <seealso cref="DeviceStatusCategory"/>
    [JsonProperty("category")]
    public string? Category { get; set; }
}
