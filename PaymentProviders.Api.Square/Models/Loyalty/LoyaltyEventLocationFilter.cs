using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Filter events by location.</summary>
public class LoyaltyEventLocationFilter
{
    /// <summary>The location IDs for loyalty events to query. If multiple values are specified, the endpoint uses a logical OR to combine them.</summary>
    [JsonProperty("location_ids")]
    public List<string>? LocationIds { get; set; }
}
