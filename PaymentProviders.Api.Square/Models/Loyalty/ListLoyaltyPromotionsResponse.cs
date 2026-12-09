using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a ListLoyaltyPromotions response. One of <c>loyalty_promotions</c>, an empty object, or <c>errors</c> is present in the response. If additional results are available, the <c>cursor</c> field is also present along with <c>loyalty_promotions</c>.</summary>
public class ListLoyaltyPromotionsResponse
{
    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The retrieved loyalty promotions.</summary>
    [JsonProperty("loyalty_promotions")]
    public List<LoyaltyPromotion>? LoyaltyPromotions { get; set; }

    /// <summary>The cursor to use in your next call to this endpoint to retrieve the next page of results for your original request. This field is present only if the request succeeded and additional results are available. For more information, see Pagination.</summary>
    [JsonProperty("cursor")]
    public string? Cursor { get; set; }
}
