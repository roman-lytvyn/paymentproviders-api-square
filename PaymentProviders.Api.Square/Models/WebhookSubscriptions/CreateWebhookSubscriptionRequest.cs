using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Creates a Subscription.</summary>
public class CreateWebhookSubscriptionRequest
{
    /// <summary>A unique string that identifies the CreateWebhookSubscription request.</summary>
    [JsonProperty("idempotency_key")]
    public string? IdempotencyKey { get; set; }

    /// <summary>The Subscription to create.</summary>
    [JsonProperty("subscription")]
    public WebhookSubscription? Subscription { get; set; }
}
