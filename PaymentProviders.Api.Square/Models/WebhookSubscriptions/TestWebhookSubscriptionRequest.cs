using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Tests a Subscription by sending a test event to its notification URL.</summary>
public class TestWebhookSubscriptionRequest
{
    /// <summary>The event type that will be used to test the Subscription. The event type must be contained in the list of event types in the Subscription.</summary>
    [JsonProperty("event_type")]
    public string? EventType { get; set; }
}
