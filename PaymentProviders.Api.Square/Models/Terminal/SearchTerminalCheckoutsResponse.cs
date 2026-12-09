using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class SearchTerminalCheckoutsResponse
{
    /// <summary>Information about errors encountered during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The requested search result of <c>TerminalCheckout</c> objects.</summary>
    [JsonProperty("checkouts")]
    public List<TerminalCheckout>? Checkouts { get; set; }

    /// <summary>The pagination cursor to be used in a subsequent request. If empty, this is the final response. See Pagination for more information.</summary>
    [JsonProperty("cursor")]
    public string? Cursor { get; set; }
}
