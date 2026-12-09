using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Details specific to electronic money payments.</summary>
public class ElectronicMoneyDetails
{
    /// <summary>Details specific to FeliCa payments.</summary>
    [JsonProperty("felica_details")]
    public FelicaDetails? FelicaDetails { get; set; }
}
