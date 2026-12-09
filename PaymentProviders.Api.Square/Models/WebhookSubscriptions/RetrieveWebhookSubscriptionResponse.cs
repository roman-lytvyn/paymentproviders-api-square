using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines the fields that are included in the response body of a request to the RetrieveWebhookSubscription endpoint. Note: if there are errors processing the request, the Subscription will not be present.</summary>
public class RetrieveWebhookSubscriptionResponse
{
    /// <summary>Information on errors encountered during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The requested Subscription.</summary>
    [JsonProperty("subscription")]
    public WebhookSubscription? Subscription { get; set; }
}
