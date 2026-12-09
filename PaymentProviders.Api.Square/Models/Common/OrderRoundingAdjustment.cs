using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>A rounding adjustment of the money being returned. Commonly used to apply cash rounding when the minimum unit of the account is smaller than the lowest physical denomination of the currency.</summary>
public class OrderRoundingAdjustment
{
    /// <summary>A unique ID that identifies the rounding adjustment only within this order.</summary>
    [JsonProperty("uid")]
    public string? Uid { get; set; }

    /// <summary>The name of the rounding adjustment from the original sale order.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The actual rounding adjustment amount.</summary>
    [JsonProperty("amount_money")]
    public Money? AmountMoney { get; set; }
}
