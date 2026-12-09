using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>A response that contains the unlinked <c>GiftCard</c> object. If the request resulted in errors, the response contains a set of <c>Error</c> objects.</summary>
public class UnlinkCustomerFromGiftCardResponse
{
    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The gift card with the ID of the unlinked customer removed from the <c>customer_ids</c> field. If no other customers are linked, the <c>customer_ids</c> field is also removed.</summary>
    [JsonProperty("gift_card")]
    public GiftCard? GiftCard { get; set; }
}
