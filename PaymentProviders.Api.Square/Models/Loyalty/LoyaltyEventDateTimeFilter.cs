using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Filter events by date time range.</summary>
public class LoyaltyEventDateTimeFilter
{
    /// <summary>The <c>created_at</c> date time range used to filter the result.</summary>
    [JsonProperty("created_at")]
    public TimeRange? CreatedAt { get; set; }
}
