using System.Collections.Generic;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Optional query parameters of <c>Invoices.ListAsync</c>.</summary>
public class InvoicesListOptions
{
    /// <summary>A pagination cursor returned by a previous call to this endpoint. Provide this cursor to retrieve the next set of results for your original query. For more information, see Pagination.</summary>
    public string? Cursor { get; set; }

    /// <summary>The maximum number of invoices to return (200 is the maximum <c>limit</c>). If not provided, the server uses a default limit of 100 invoices.</summary>
    public long? Limit { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        SquareQuery.From(null)
            .Add("cursor", Cursor)
            .Add("limit", Limit)
            .Values;
}
