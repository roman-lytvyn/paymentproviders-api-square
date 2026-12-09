using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Details about the device that took the payment.</summary>
public class DeviceDetails
{
    /// <summary>The Square-issued ID of the device.</summary>
    [JsonProperty("device_id")]
    public string? DeviceId { get; set; }

    /// <summary>The Square-issued installation ID for the device.</summary>
    [JsonProperty("device_installation_id")]
    public string? DeviceInstallationId { get; set; }

    /// <summary>The name of the device set by the seller.</summary>
    [JsonProperty("device_name")]
    public string? DeviceName { get; set; }
}
