using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines the fields that are included in the response body of a request to the SearchEvents endpoint. Note: if there are errors processing the request, the events field will not be present.</summary>
public class SearchEventsResponse
{
    /// <summary>Information on errors encountered during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The list of Events returned by the search.</summary>
    [JsonProperty("events")]
    public List<SquareEvent>? Events { get; set; }

    /// <summary>Contains the metadata of an event. For more information, see Event.</summary>
    [JsonProperty("metadata")]
    public List<EventMetadata>? Metadata { get; set; }

    /// <summary>When a response is truncated, it includes a cursor that you can use in a subsequent request to fetch the next set of events. If empty, this is the final response. For more information, see Pagination.</summary>
    [JsonProperty("cursor")]
    public string? Cursor { get; set; }
}
