using System.Collections.Generic;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Optional query parameters of <c>LocationCustomAttributes.ListAsync</c>.</summary>
public class LocationCustomAttributesListOptions
{
    /// <summary>Filters the <c>CustomAttributeDefinition</c> results by their <c>visibility</c> values.</summary>
    /// <seealso cref="VisibilityFilter"/>
    public string? VisibilityFilter { get; set; }

    /// <summary>The maximum number of results to return in a single paged response. This limit is advisory. The response might contain more or fewer results. The minimum value is 1 and the maximum value is 100. The default value is 20. For more information, see Pagination.</summary>
    public long? Limit { get; set; }

    /// <summary>The cursor returned in the paged response from the previous call to this endpoint. Provide this cursor to retrieve the next page of results for your original request. For more information, see Pagination.</summary>
    public string? Cursor { get; set; }

    /// <summary>Indicates whether to return the custom attribute definition in the <c>definition</c> field of each custom attribute. Set this parameter to <c>true</c> to get the name and description of each custom attribute, information about the data type, or other definition details. The default value is <c>false</c>.</summary>
    public bool? WithDefinitions { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        SquareQuery.From(null)
            .Add("visibility_filter", VisibilityFilter)
            .Add("limit", Limit)
            .Add("cursor", Cursor)
            .Add("with_definitions", WithDefinitions)
            .Values;
}
