using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines the fields that are included in the request body for the BulkRetrieveChannels endpoint.</summary>
public class BulkRetrieveChannelsResponse
{
    /// <summary>Information about errors encountered during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>A map of channel IDs to channel responses which tell whether retrieval for a specific channel is success or not. Channel response of a success retrieval would contain channel info whereas channel response of a failed retrieval would have error info.</summary>
    [JsonProperty("responses")]
    public Dictionary<string, RetrieveChannelResponse>? Responses { get; set; }
}
