using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a <c>ListSites</c> response. The response can include either <c>sites</c> or <c>errors</c>.</summary>
public class ListSitesResponse
{
    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The sites that belong to the seller.</summary>
    [JsonProperty("sites")]
    public List<Site>? Sites { get; set; }
}
