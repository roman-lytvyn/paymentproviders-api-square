using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>A response that contains a <c>GiftCard</c> object. If the request resulted in errors, the response contains a set of <c>Error</c> objects.</summary>
public class RetrieveGiftCardFromNonceResponse
{
    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The retrieved gift card.</summary>
    [JsonProperty("gift_card")]
    public GiftCard? GiftCard { get; set; }
}
