using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class DeviceComponentDetailsEthernetDetails
{
    /// <summary>A boolean to represent whether the Ethernet interface is currently active.</summary>
    [JsonProperty("active")]
    public bool? Active { get; set; }

    /// <summary>The string representation of the device’s IPv4 address.</summary>
    [JsonProperty("ip_address_v4")]
    public string? IpAddressV4 { get; set; }

    /// <summary>The mac address of the device in this network.</summary>
    [JsonProperty("mac_address")]
    public string? MacAddress { get; set; }
}
