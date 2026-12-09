using System.Collections.Generic;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Optional query parameters of <c>Labor.ListWorkweekConfigsAsync</c>.</summary>
public class LaborListWorkweekConfigsOptions
{
    /// <summary>The maximum number of <c>WorkweekConfigs</c> results to return per page.</summary>
    public long? Limit { get; set; }

    /// <summary>A pointer to the next page of <c>WorkweekConfig</c> results to fetch.</summary>
    public string? Cursor { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        SquareQuery.From(null)
            .Add("limit", Limit)
            .Add("cursor", Cursor)
            .Values;
}
