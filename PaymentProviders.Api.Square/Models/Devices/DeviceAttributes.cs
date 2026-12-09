using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class DeviceAttributes
{
    /// <summary>The device type. See DeviceType for possible values</summary>
    /// <seealso cref="DeviceAttributesDeviceType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>The maker of the device.</summary>
    [JsonProperty("manufacturer")]
    public string? Manufacturer { get; set; }

    /// <summary>The specific model of the device.</summary>
    [JsonProperty("model")]
    public string? Model { get; set; }

    /// <summary>A seller-specified name for the device.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The manufacturer-supplied identifier for the device (where available). In many cases, this identifier will be a serial number.</summary>
    [JsonProperty("manufacturers_id")]
    public string? ManufacturersId { get; set; }

    /// <summary>The RFC 3339-formatted value of the most recent update to the device information. (Could represent any field update on the device.)</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }

    /// <summary>The current version of software installed on the device.</summary>
    [JsonProperty("version")]
    public string? Version { get; set; }

    /// <summary>The merchant_token identifying the merchant controlling the device.</summary>
    [JsonProperty("merchant_token")]
    public string? MerchantToken { get; set; }
}
