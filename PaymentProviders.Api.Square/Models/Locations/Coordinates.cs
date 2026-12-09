using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Latitude and longitude coordinates.</summary>
public class Coordinates
{
    /// <summary>The latitude of the coordinate expressed in degrees.</summary>
    [JsonProperty("latitude")]
    public decimal? Latitude { get; set; }

    /// <summary>The longitude of the coordinate expressed in degrees.</summary>
    [JsonProperty("longitude")]
    public decimal? Longitude { get; set; }
}
