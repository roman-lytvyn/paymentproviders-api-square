using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class DeviceComponentDetailsWiFiDetails
{
    /// <summary>A boolean to represent whether the WiFI interface is currently active.</summary>
    [JsonProperty("active")]
    public bool? Active { get; set; }

    /// <summary>The name of the connected WIFI network.</summary>
    [JsonProperty("ssid")]
    public string? Ssid { get; set; }

    /// <summary>The string representation of the device’s IPv4 address.</summary>
    [JsonProperty("ip_address_v4")]
    public string? IpAddressV4 { get; set; }

    /// <summary>The security protocol for a secure connection (e.g. WPA2). None provided if the connection is unsecured.</summary>
    [JsonProperty("secure_connection")]
    public string? SecureConnection { get; set; }

    /// <summary>A representation of signal strength of the WIFI network connection.</summary>
    [JsonProperty("signal_strength")]
    public DeviceComponentDetailsMeasurement? SignalStrength { get; set; }

    /// <summary>The mac address of the device in this network.</summary>
    [JsonProperty("mac_address")]
    public string? MacAddress { get; set; }
}
