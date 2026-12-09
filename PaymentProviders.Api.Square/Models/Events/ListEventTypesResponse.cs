using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines the fields that are included in the response body of a request to the ListEventTypes endpoint. Note: if there are errors processing the request, the event types field will not be present.</summary>
public class ListEventTypesResponse
{
    /// <summary>Information on errors encountered during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The list of event types.</summary>
    [JsonProperty("event_types")]
    public List<string>? EventTypes { get; set; }

    /// <summary>Contains the metadata of an event type. For more information, see EventTypeMetadata.</summary>
    [JsonProperty("metadata")]
    public List<EventTypeMetadata>? Metadata { get; set; }
}
