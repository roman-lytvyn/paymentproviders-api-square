using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Criteria to filter events by.</summary>
public class SearchEventsFilter
{
    /// <summary>Filter events by event types.</summary>
    [JsonProperty("event_types")]
    public List<string>? EventTypes { get; set; }

    /// <summary>Filter events by merchant.</summary>
    [JsonProperty("merchant_ids")]
    public List<string>? MerchantIds { get; set; }

    /// <summary>Filter events by location.</summary>
    [JsonProperty("location_ids")]
    public List<string>? LocationIds { get; set; }

    /// <summary>Filter events by when they were created.</summary>
    [JsonProperty("created_at")]
    public TimeRange? CreatedAt { get; set; }
}
