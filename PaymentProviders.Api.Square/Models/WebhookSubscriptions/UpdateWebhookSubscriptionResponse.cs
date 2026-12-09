using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines the fields that are included in the response body of a request to the UpdateWebhookSubscription endpoint. Note: If there are errors processing the request, the Subscription is not present.</summary>
public class UpdateWebhookSubscriptionResponse
{
    /// <summary>Information on errors encountered during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The updated Subscription.</summary>
    [JsonProperty("subscription")]
    public WebhookSubscription? Subscription { get; set; }
}
