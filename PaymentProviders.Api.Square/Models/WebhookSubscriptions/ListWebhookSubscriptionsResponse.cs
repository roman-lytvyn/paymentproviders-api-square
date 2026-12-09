using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines the fields that are included in the response body of a request to the ListWebhookSubscriptions endpoint. Note: if there are errors processing the request, the subscriptions field will not be present.</summary>
public class ListWebhookSubscriptionsResponse
{
    /// <summary>Information on errors encountered during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The requested list of Subscriptions.</summary>
    [JsonProperty("subscriptions")]
    public List<WebhookSubscription>? Subscriptions { get; set; }

    /// <summary>The pagination cursor to be used in a subsequent request. If empty, this is the final response. For more information, see Pagination.</summary>
    [JsonProperty("cursor")]
    public string? Cursor { get; set; }
}
