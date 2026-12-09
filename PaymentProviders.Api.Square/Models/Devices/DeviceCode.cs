using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class DeviceCode
{
    /// <summary>The unique id for this device code.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>An optional user-defined name for the device code.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The unique code that can be used to login.</summary>
    [JsonProperty("code")]
    public string? Code { get; set; }

    /// <summary>The unique id of the device that used this code. Populated when the device is paired up.</summary>
    [JsonProperty("device_id")]
    public string? DeviceId { get; set; }

    /// <summary>The targeting product type of the device code.</summary>
    [JsonProperty("product_type")]
    public string? ProductType { get; set; }

    /// <summary>The location assigned to this code.</summary>
    [JsonProperty("location_id")]
    public string? LocationId { get; set; }

    /// <summary>The pairing status of the device code. See DeviceCodeStatus for possible values</summary>
    /// <seealso cref="DeviceCodeStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>When this DeviceCode will expire and no longer login. Timestamp in RFC 3339 format.</summary>
    [JsonProperty("pair_by")]
    public string? PairBy { get; set; }

    /// <summary>When this DeviceCode was created. Timestamp in RFC 3339 format.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>When this DeviceCode's status was last changed. Timestamp in RFC 3339 format.</summary>
    [JsonProperty("status_changed_at")]
    public string? StatusChangedAt { get; set; }

    /// <summary>When this DeviceCode was paired. Timestamp in RFC 3339 format.</summary>
    [JsonProperty("paired_at")]
    public string? PairedAt { get; set; }
}
