using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Contains metadata about a particular Event.</summary>
public class EventMetadata
{
    /// <summary>A unique ID for the event.</summary>
    [JsonProperty("event_id")]
    public string? EventId { get; set; }

    /// <summary>The API version of the event. This corresponds to the default API version of the developer application at the time when the event was created.</summary>
    [JsonProperty("api_version")]
    public string? ApiVersion { get; set; }
}
