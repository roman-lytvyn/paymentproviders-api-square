using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Updates a Subscription by replacing the existing signature key with a new one.</summary>
public class UpdateWebhookSubscriptionSignatureKeyRequest
{
    /// <summary>A unique string that identifies the UpdateWebhookSubscriptionSignatureKey request.</summary>
    [JsonProperty("idempotency_key")]
    public string? IdempotencyKey { get; set; }
}
