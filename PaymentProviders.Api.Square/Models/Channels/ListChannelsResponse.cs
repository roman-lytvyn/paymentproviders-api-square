using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class ListChannelsResponse
{
    /// <summary>Information about errors encountered during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>List of requested Channel.</summary>
    [JsonProperty("channels")]
    public List<Channel>? Channels { get; set; }

    /// <summary>The token required to retrieve the next page of results.</summary>
    [JsonProperty("cursor")]
    public string? Cursor { get; set; }
}
