using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Filter events by event type.</summary>
public class LoyaltyEventTypeFilter
{
    /// <summary>The loyalty event types used to filter the result. If multiple values are specified, the endpoint uses a logical OR to combine them. See LoyaltyEventType for possible values</summary>
    /// <seealso cref="LoyaltyEventType"/>
    [JsonProperty("types")]
    public List<string>? Types { get; set; }
}
