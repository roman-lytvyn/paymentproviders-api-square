using System.Collections.Generic;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Optional query parameters of <c>Bookings.ListLocationProfilesAsync</c>.</summary>
public class BookingsListLocationProfilesOptions
{
    /// <summary>The maximum number of results to return in a paged response.</summary>
    public long? Limit { get; set; }

    /// <summary>The pagination cursor from the preceding response to return the next page of the results. Do not set this when retrieving the first page of the results.</summary>
    public string? Cursor { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        SquareQuery.From(null)
            .Add("limit", Limit)
            .Add("cursor", Cursor)
            .Values;
}
