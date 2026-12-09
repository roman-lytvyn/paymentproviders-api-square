using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class Device
{
    /// <summary>A synthetic identifier for the device. The identifier includes a standardized prefix and is otherwise an opaque id generated from key device fields.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>A collection of DeviceAttributes representing the device.</summary>
    [JsonProperty("attributes")]
    public DeviceAttributes? Attributes { get; set; }

    /// <summary>A list of components applicable to the device.</summary>
    [JsonProperty("components")]
    public List<Component>? Components { get; set; }

    /// <summary>The current status of the device.</summary>
    [JsonProperty("status")]
    public DeviceStatus? Status { get; set; }
}
