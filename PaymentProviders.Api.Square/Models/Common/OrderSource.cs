using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents the origination details of an order.</summary>
public class OrderSource
{
    /// <summary>The name used to identify the place (physical or digital) that an order originates. If unset, the name defaults to the name of the application that created the order.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }
}
