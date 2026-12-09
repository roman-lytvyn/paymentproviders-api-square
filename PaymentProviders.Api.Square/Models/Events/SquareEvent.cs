using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class SquareEvent
{
    /// <summary>The ID of the target merchant associated with the event.</summary>
    [JsonProperty("merchant_id")]
    public string? MerchantId { get; set; }

    /// <summary>The ID of the target location associated with the event.</summary>
    [JsonProperty("location_id")]
    public string? LocationId { get; set; }

    /// <summary>The type of event this represents.</summary>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>A unique ID for the event.</summary>
    [JsonProperty("event_id")]
    public string? EventId { get; set; }

    /// <summary>Timestamp of when the event was created, in RFC 3339 format.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>The data associated with the event.</summary>
    [JsonProperty("data")]
    public EventData? Data { get; set; }
}
