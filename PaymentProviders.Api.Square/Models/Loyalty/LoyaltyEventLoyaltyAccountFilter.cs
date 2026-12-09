using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Filter events by loyalty account.</summary>
public class LoyaltyEventLoyaltyAccountFilter
{
    /// <summary>The ID of the loyalty account associated with loyalty events.</summary>
    [JsonProperty("loyalty_account_id")]
    public string? LoyaltyAccountId { get; set; }
}
