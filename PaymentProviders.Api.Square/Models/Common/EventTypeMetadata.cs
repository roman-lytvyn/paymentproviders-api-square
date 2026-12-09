using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Contains the metadata of a webhook event type.</summary>
public class EventTypeMetadata
{
    /// <summary>The event type.</summary>
    [JsonProperty("event_type")]
    public string? EventType { get; set; }

    /// <summary>The API version at which the event type was introduced.</summary>
    [JsonProperty("api_version_introduced")]
    public string? ApiVersionIntroduced { get; set; }

    /// <summary>The release status of the event type.</summary>
    [JsonProperty("release_status")]
    public string? ReleaseStatus { get; set; }
}
