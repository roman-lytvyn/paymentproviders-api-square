using System.Collections.Generic;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Optional query parameters of <c>CustomerCustomAttributes.ListDefinitionsAsync</c>.</summary>
public class CustomerCustomAttributesListDefinitionsOptions
{
    /// <summary>The maximum number of results to return in a single paged response. This limit is advisory. The response might contain more or fewer results. The minimum value is 1 and the maximum value is 100. The default value is 20. For more information, see Pagination.</summary>
    public long? Limit { get; set; }

    /// <summary>The cursor returned in the paged response from the previous call to this endpoint. Provide this cursor to retrieve the next page of results for your original request. For more information, see Pagination.</summary>
    public string? Cursor { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        SquareQuery.From(null)
            .Add("limit", Limit)
            .Add("cursor", Cursor)
            .Values;
}
