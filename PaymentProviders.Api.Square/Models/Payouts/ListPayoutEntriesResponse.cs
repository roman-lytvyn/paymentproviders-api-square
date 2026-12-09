using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>The response to retrieve payout records entries.</summary>
public class ListPayoutEntriesResponse
{
    /// <summary>The requested list of payout entries, ordered with the given or default sort order.</summary>
    [JsonProperty("payout_entries")]
    public List<PayoutEntry>? PayoutEntries { get; set; }

    /// <summary>The pagination cursor to be used in a subsequent request. If empty, this is the final response. For more information, see Pagination.</summary>
    [JsonProperty("cursor")]
    public string? Cursor { get; set; }

    /// <summary>Information about errors encountered during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
