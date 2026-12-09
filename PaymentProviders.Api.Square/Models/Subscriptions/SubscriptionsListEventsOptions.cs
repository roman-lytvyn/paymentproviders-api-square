using System.Collections.Generic;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Optional query parameters of <c>Subscriptions.ListEventsAsync</c>.</summary>
public class SubscriptionsListEventsOptions
{
    /// <summary>When the total number of resulting subscription events exceeds the limit of a paged response, specify the cursor returned from a preceding response here to fetch the next set of results. If the cursor is unset, the response contains the last page of the results. For more information, see Pagination.</summary>
    public string? Cursor { get; set; }

    /// <summary>The upper limit on the number of subscription events to return in a paged response.</summary>
    public long? Limit { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        SquareQuery.From(null)
            .Add("cursor", Cursor)
            .Add("limit", Limit)
            .Values;
}
