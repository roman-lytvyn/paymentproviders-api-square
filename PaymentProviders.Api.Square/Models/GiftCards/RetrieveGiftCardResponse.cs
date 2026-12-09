using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>A response that contains a <c>GiftCard</c>. The response might contain a set of <c>Error</c> objects if the request resulted in errors.</summary>
public class RetrieveGiftCardResponse
{
    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The gift card retrieved.</summary>
    [JsonProperty("gift_card")]
    public GiftCard? GiftCard { get; set; }
}
