using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a query used to search for loyalty events.</summary>
public class LoyaltyEventQuery
{
    /// <summary>The query filter criteria.</summary>
    [JsonProperty("filter")]
    public LoyaltyEventFilter? Filter { get; set; }
}
