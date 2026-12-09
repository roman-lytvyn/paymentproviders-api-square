using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Contains the name and abbreviation for standard measurement unit.</summary>
public class StandardUnitDescription
{
    /// <summary>Identifies the measurement unit being described.</summary>
    [JsonProperty("unit")]
    public MeasurementUnit? Unit { get; set; }

    /// <summary>UI display name of the measurement unit. For example, 'Pound'.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>UI display abbreviation for the measurement unit. For example, 'lb'.</summary>
    [JsonProperty("abbreviation")]
    public string? Abbreviation { get; set; }
}
