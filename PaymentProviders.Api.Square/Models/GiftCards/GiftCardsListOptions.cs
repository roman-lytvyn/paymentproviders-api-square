using System.Collections.Generic;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Optional query parameters of <c>GiftCards.ListAsync</c>.</summary>
public class GiftCardsListOptions
{
    /// <summary>If a type is provided, the endpoint returns gift cards of the specified type. Otherwise, the endpoint returns gift cards of all types.</summary>
    public string? Type { get; set; }

    /// <summary>If a state is provided, the endpoint returns the gift cards in the specified state. Otherwise, the endpoint returns the gift cards of all states.</summary>
    public string? State { get; set; }

    /// <summary>If a limit is provided, the endpoint returns only the specified number of results per page. The maximum value is 200. The default value is 30. For more information, see Pagination.</summary>
    public long? Limit { get; set; }

    /// <summary>A pagination cursor returned by a previous call to this endpoint. Provide this cursor to retrieve the next set of results for the original query. If a cursor is not provided, the endpoint returns the first page of the results. For more information, see Pagination.</summary>
    public string? Cursor { get; set; }

    /// <summary>If a customer ID is provided, the endpoint returns only the gift cards linked to the specified customer.</summary>
    public string? CustomerId { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        SquareQuery.From(null)
            .Add("type", Type)
            .Add("state", State)
            .Add("limit", Limit)
            .Add("cursor", Cursor)
            .Add("customer_id", CustomerId)
            .Values;
}
