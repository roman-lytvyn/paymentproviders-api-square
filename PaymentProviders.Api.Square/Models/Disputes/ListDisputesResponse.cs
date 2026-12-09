using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines fields in a <c>ListDisputes</c> response.</summary>
public class ListDisputesResponse
{
    /// <summary>Information about errors encountered during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The list of disputes.</summary>
    [JsonProperty("disputes")]
    public List<Dispute>? Disputes { get; set; }

    /// <summary>The pagination cursor to be used in a subsequent request. If unset, this is the final response. For more information, see Pagination.</summary>
    [JsonProperty("cursor")]
    public string? Cursor { get; set; }
}
