using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>A response that contains a list of <c>GiftCard</c> objects. If the request resulted in errors, the response contains a set of <c>Error</c> objects.</summary>
public class ListGiftCardsResponse
{
    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The requested gift cards or an empty object if none are found.</summary>
    [JsonProperty("gift_cards")]
    public List<GiftCard>? GiftCards { get; set; }

    /// <summary>When a response is truncated, it includes a cursor that you can use in a subsequent request to retrieve the next set of gift cards. If a cursor is not present, this is the final response. For more information, see Pagination.</summary>
    [JsonProperty("cursor")]
    public string? Cursor { get; set; }
}
