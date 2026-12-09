using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines the fields that are included in the response body of a request to the ListCards endpoint. Note: if there are errors processing the request, the card field will not be present.</summary>
public class ListCardsResponse
{
    /// <summary>Information on errors encountered during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The requested list of <c>Card</c>s.</summary>
    [JsonProperty("cards")]
    public List<Card>? Cards { get; set; }

    /// <summary>The pagination cursor to be used in a subsequent request. If empty, this is the final response. See Pagination for more information.</summary>
    [JsonProperty("cursor")]
    public string? Cursor { get; set; }
}
