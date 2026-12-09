using System.Collections.Generic;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Optional query parameters of <c>CustomerSegments.ListAsync</c>.</summary>
public class CustomerSegmentsListOptions
{
    /// <summary>A pagination cursor returned by previous calls to <c>ListCustomerSegments</c>. This cursor is used to retrieve the next set of query results. For more information, see Pagination.</summary>
    public string? Cursor { get; set; }

    /// <summary>The maximum number of results to return in a single page. This limit is advisory. The response might contain more or fewer results. If the specified limit is less than 1 or greater than 50, Square returns a <c>400 VALUE_TOO_LOW</c> or <c>400 VALUE_TOO_HIGH</c> error. The default value is 50. For more information, see Pagination.</summary>
    public long? Limit { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        SquareQuery.From(null)
            .Add("cursor", Cursor)
            .Add("limit", Limit)
            .Values;
}
