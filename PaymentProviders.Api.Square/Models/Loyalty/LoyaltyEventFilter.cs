using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>The filtering criteria. If the request specifies multiple filters, the endpoint uses a logical AND to evaluate them.</summary>
public class LoyaltyEventFilter
{
    /// <summary>Filter events by loyalty account.</summary>
    [JsonProperty("loyalty_account_filter")]
    public LoyaltyEventLoyaltyAccountFilter? LoyaltyAccountFilter { get; set; }

    /// <summary>Filter events by event type.</summary>
    [JsonProperty("type_filter")]
    public LoyaltyEventTypeFilter? TypeFilter { get; set; }

    /// <summary>Filter events by date time range. For each range, the start time is inclusive and the end time is exclusive.</summary>
    [JsonProperty("date_time_filter")]
    public LoyaltyEventDateTimeFilter? DateTimeFilter { get; set; }

    /// <summary>Filter events by location.</summary>
    [JsonProperty("location_filter")]
    public LoyaltyEventLocationFilter? LocationFilter { get; set; }

    /// <summary>Filter events by the order associated with the event.</summary>
    [JsonProperty("order_filter")]
    public LoyaltyEventOrderFilter? OrderFilter { get; set; }
}
