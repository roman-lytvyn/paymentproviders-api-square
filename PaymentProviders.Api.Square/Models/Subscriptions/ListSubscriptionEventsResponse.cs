using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines output parameters in a response from the ListSubscriptionEvents.</summary>
public class ListSubscriptionEventsResponse
{
    /// <summary>Errors encountered during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The retrieved subscription events.</summary>
    [JsonProperty("subscription_events")]
    public List<SubscriptionEvent>? SubscriptionEvents { get; set; }

    /// <summary>When the total number of resulting subscription events exceeds the limit of a paged response, the response includes a cursor for you to use in a subsequent request to fetch the next set of events. If the cursor is unset, the response contains the last page of the results. For more information, see Pagination.</summary>
    [JsonProperty("cursor")]
    public string? Cursor { get; set; }
}
