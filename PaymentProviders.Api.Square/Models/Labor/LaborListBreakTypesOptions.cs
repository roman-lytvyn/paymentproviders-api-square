using System.Collections.Generic;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Optional query parameters of <c>Labor.ListBreakTypesAsync</c>.</summary>
public class LaborListBreakTypesOptions
{
    /// <summary>Filter the returned <c>BreakType</c> results to only those that are associated with the specified location.</summary>
    public string? LocationId { get; set; }

    /// <summary>The maximum number of <c>BreakType</c> results to return per page. The number can range between 1 and 200. The default is 200.</summary>
    public long? Limit { get; set; }

    /// <summary>A pointer to the next page of <c>BreakType</c> results to fetch.</summary>
    public string? Cursor { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        SquareQuery.From(null)
            .Add("location_id", LocationId)
            .Add("limit", Limit)
            .Add("cursor", Cursor)
            .Values;
}
