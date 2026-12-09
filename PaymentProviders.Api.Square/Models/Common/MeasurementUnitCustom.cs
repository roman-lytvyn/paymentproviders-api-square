using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>The information needed to define a custom unit, provided by the seller.</summary>
public class MeasurementUnitCustom
{
    /// <summary>The name of the custom unit, for example "bushel".</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The abbreviation of the custom unit, such as "bsh" (bushel). This appears in the cart for the Point of Sale app, and in reports.</summary>
    [JsonProperty("abbreviation")]
    public string? Abbreviation { get; set; }
}
