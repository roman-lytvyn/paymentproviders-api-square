using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Filter events by the order associated with the event.</summary>
public class LoyaltyEventOrderFilter
{
    /// <summary>The ID of the order associated with the event.</summary>
    [JsonProperty("order_id")]
    public string? OrderId { get; set; }
}
