using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents the details of a webhook subscription, including notification URL, event types, and signature key.</summary>
public class SubscriptionTestResult
{
    /// <summary>A Square-generated unique ID for the subscription test result.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The status code returned by the subscription notification URL.</summary>
    [JsonProperty("status_code")]
    public long? StatusCode { get; set; }

    /// <summary>An object containing the payload of the test event. For example, a <c>payment.created</c> event.</summary>
    [JsonProperty("payload")]
    public string? Payload { get; set; }

    /// <summary>The timestamp of when the subscription was created, in RFC 3339 format. For example, "2016-09-04T23:59:33.123Z".</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>The timestamp of when the subscription was updated, in RFC 3339 format. For example, "2016-09-04T23:59:33.123Z". Because a subscription test result is unique, this field is the same as the <c>created_at</c> field.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }
}
