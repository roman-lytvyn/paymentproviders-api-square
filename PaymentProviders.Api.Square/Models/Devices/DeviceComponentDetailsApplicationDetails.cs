using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class DeviceComponentDetailsApplicationDetails
{
    /// <summary>The type of application. See ApplicationType for possible values</summary>
    [JsonProperty("application_type")]
    public string? ApplicationType { get; set; }

    /// <summary>The version of the application.</summary>
    [JsonProperty("version")]
    public string? Version { get; set; }

    /// <summary>The location_id of the session for the application.</summary>
    [JsonProperty("session_location")]
    public string? SessionLocation { get; set; }

    /// <summary>The id of the device code that was used to log in to the device.</summary>
    [JsonProperty("device_code_id")]
    public string? DeviceCodeId { get; set; }
}
