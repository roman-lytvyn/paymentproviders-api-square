using System.Collections.Generic;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Optional query parameters of <c>Loyalty.ListLoyaltyPromotionsAsync</c>.</summary>
public class LoyaltyListLoyaltyPromotionsOptions
{
    /// <summary>The status to filter the results by. If a status is provided, only loyalty promotions with the specified status are returned. Otherwise, all loyalty promotions associated with the loyalty program are returned.</summary>
    /// <seealso cref="LoyaltyPromotionStatus"/>
    public string? Status { get; set; }

    /// <summary>The cursor returned in the paged response from the previous call to this endpoint. Provide this cursor to retrieve the next page of results for your original request. For more information, see Pagination.</summary>
    public string? Cursor { get; set; }

    /// <summary>The maximum number of results to return in a single paged response. The minimum value is 1 and the maximum value is 30. The default value is 30. For more information, see Pagination.</summary>
    public long? Limit { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        SquareQuery.From(null)
            .Add("status", Status)
            .Add("cursor", Cursor)
            .Add("limit", Limit)
            .Values;
}
