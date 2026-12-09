using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class ShippingFee
{
    /// <summary>The name for the shipping fee.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The amount and currency for the shipping fee.</summary>
    [JsonProperty("charge")]
    public Money? Charge { get; set; }
}
