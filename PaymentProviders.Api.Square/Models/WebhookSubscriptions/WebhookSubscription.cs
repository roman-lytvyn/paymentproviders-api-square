using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents the details of a webhook subscription, including notification URL, event types, and signature key.</summary>
public class WebhookSubscription
{
    /// <summary>A Square-generated unique ID for the subscription.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The name of this subscription.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>Indicates whether the subscription is enabled (<c>true</c>) or not (<c>false</c>).</summary>
    [JsonProperty("enabled")]
    public bool? Enabled { get; set; }

    /// <summary>The event types associated with this subscription.</summary>
    [JsonProperty("event_types")]
    public List<string>? EventTypes { get; set; }

    /// <summary>The URL to which webhooks are sent.</summary>
    [JsonProperty("notification_url")]
    public string? NotificationUrl { get; set; }

    /// <summary>The API version of the subscription. This field is optional for <c>CreateWebhookSubscription</c>. The value defaults to the API version used by the application.</summary>
    [JsonProperty("api_version")]
    public string? ApiVersion { get; set; }

    /// <summary>The Square-generated signature key used to validate the origin of the webhook event.</summary>
    [JsonProperty("signature_key")]
    public string? SignatureKey { get; set; }

    /// <summary>The timestamp of when the subscription was created, in RFC 3339 format. For example, "2016-09-04T23:59:33.123Z".</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>The timestamp of when the subscription was last updated, in RFC 3339 format. For example, "2016-09-04T23:59:33.123Z".</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }
}
