using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines the fields that are included in the request body for the BulkRetrieveChannels endpoint.</summary>
public class BulkRetrieveChannelsRequest
{
    [JsonProperty("channel_ids")]
    public List<string>? ChannelIds { get; set; }
}
