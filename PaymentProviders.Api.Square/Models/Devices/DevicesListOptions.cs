using System.Collections.Generic;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Optional query parameters of <c>Devices.ListAsync</c>.</summary>
public class DevicesListOptions
{
    /// <summary>A pagination cursor returned by a previous call to this endpoint. Provide this cursor to retrieve the next set of results for the original query. See Pagination for more information.</summary>
    public string? Cursor { get; set; }

    /// <summary>The order in which results are listed. - <c>ASC</c> - Oldest to newest. - <c>DESC</c> - Newest to oldest (default).</summary>
    /// <seealso cref="SortOrder"/>
    public string? SortOrder { get; set; }

    /// <summary>The number of results to return in a single page.</summary>
    public long? Limit { get; set; }

    /// <summary>If present, only returns devices at the target location.</summary>
    public string? LocationId { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        SquareQuery.From(null)
            .Add("cursor", Cursor)
            .Add("sort_order", SortOrder)
            .Add("limit", Limit)
            .Add("location_id", LocationId)
            .Values;
}
