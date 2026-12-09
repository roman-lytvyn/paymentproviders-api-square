using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class CashDrawerDevice
{
    /// <summary>The device Square-issued ID</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The device merchant-specified name.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }
}
