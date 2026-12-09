using System.Collections.Generic;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Optional query parameters of <c>Customers.ListAsync</c>.</summary>
public class CustomersListOptions
{
    /// <summary>A pagination cursor returned by a previous call to this endpoint. Provide this cursor to retrieve the next set of results for your original query. For more information, see Pagination.</summary>
    public string? Cursor { get; set; }

    /// <summary>The maximum number of results to return in a single page. This limit is advisory. The response might contain more or fewer results. If the specified limit is less than 1 or greater than 100, Square returns a <c>400 VALUE_TOO_LOW</c> or <c>400 VALUE_TOO_HIGH</c> error. The default value is 100. For more information, see Pagination.</summary>
    public long? Limit { get; set; }

    /// <summary>Indicates how customers should be sorted. The default value is <c>DEFAULT</c>.</summary>
    /// <seealso cref="CustomerSortField"/>
    public string? SortField { get; set; }

    /// <summary>Indicates whether customers should be sorted in ascending (<c>ASC</c>) or descending (<c>DESC</c>) order. The default value is <c>ASC</c>.</summary>
    /// <seealso cref="SortOrder"/>
    public string? SortOrder { get; set; }

    /// <summary>Indicates whether to return the total count of customers in the <c>count</c> field of the response. The default value is <c>false</c>.</summary>
    public bool? Count { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        SquareQuery.From(null)
            .Add("cursor", Cursor)
            .Add("limit", Limit)
            .Add("sort_field", SortField)
            .Add("sort_order", SortOrder)
            .Add("count", Count)
            .Values;
}
