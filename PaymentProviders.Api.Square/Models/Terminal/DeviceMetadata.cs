using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class DeviceMetadata
{
    /// <summary>The Terminal’s remaining battery percentage, between 1-100.</summary>
    [JsonProperty("battery_percentage")]
    public string? BatteryPercentage { get; set; }

    /// <summary>The current charging state of the Terminal. Options: <c>CHARGING</c>, <c>NOT_CHARGING</c></summary>
    [JsonProperty("charging_state")]
    public string? ChargingState { get; set; }

    /// <summary>The ID of the Square seller business location associated with the Terminal.</summary>
    [JsonProperty("location_id")]
    public string? LocationId { get; set; }

    /// <summary>The ID of the Square merchant account that is currently signed-in to the Terminal.</summary>
    [JsonProperty("merchant_id")]
    public string? MerchantId { get; set; }

    /// <summary>The Terminal’s current network connection type. Options: <c>WIFI</c>, <c>ETHERNET</c></summary>
    [JsonProperty("network_connection_type")]
    public string? NetworkConnectionType { get; set; }

    /// <summary>The country in which the Terminal is authorized to take payments.</summary>
    [JsonProperty("payment_region")]
    public string? PaymentRegion { get; set; }

    /// <summary>The unique identifier assigned to the Terminal, which can be found on the lower back of the device.</summary>
    [JsonProperty("serial_number")]
    public string? SerialNumber { get; set; }

    /// <summary>The current version of the Terminal’s operating system.</summary>
    [JsonProperty("os_version")]
    public string? OsVersion { get; set; }

    /// <summary>The current version of the application running on the Terminal.</summary>
    [JsonProperty("app_version")]
    public string? AppVersion { get; set; }

    /// <summary>The name of the Wi-Fi network to which the Terminal is connected.</summary>
    [JsonProperty("wifi_network_name")]
    public string? WifiNetworkName { get; set; }

    /// <summary>The signal strength of the Wi-FI network connection. Options: <c>POOR</c>, <c>FAIR</c>, <c>GOOD</c>, <c>EXCELLENT</c></summary>
    [JsonProperty("wifi_network_strength")]
    public string? WifiNetworkStrength { get; set; }

    /// <summary>The IP address of the Terminal.</summary>
    [JsonProperty("ip_address")]
    public string? IpAddress { get; set; }
}
