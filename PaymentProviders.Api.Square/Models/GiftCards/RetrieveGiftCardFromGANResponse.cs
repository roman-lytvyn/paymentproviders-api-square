using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>A response that contains a <c>GiftCard</c>. This response might contain a set of <c>Error</c> objects if the request resulted in errors.</summary>
public class RetrieveGiftCardFromGANResponse
{
    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>A gift card that was fetched, if present. It returns empty if an error occurred.</summary>
    [JsonProperty("gift_card")]
    public GiftCard? GiftCard { get; set; }
}
