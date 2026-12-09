using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Updates a Subscription.</summary>
public class UpdateWebhookSubscriptionRequest
{
    /// <summary>The Subscription to update.</summary>
    [JsonProperty("subscription")]
    public WebhookSubscription? Subscription { get; set; }
}
