using System.Collections.Generic;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Optional query parameters of <c>Disputes.ListAsync</c>.</summary>
public class DisputesListOptions
{
    /// <summary>A pagination cursor returned by a previous call to this endpoint. Provide this cursor to retrieve the next set of results for the original query. For more information, see Pagination.</summary>
    public string? Cursor { get; set; }

    /// <summary>The dispute states used to filter the result. If not specified, the endpoint returns all disputes.</summary>
    /// <seealso cref="DisputeState"/>
    public string? States { get; set; }

    /// <summary>The ID of the location for which to return a list of disputes. If not specified, the endpoint returns disputes associated with all locations.</summary>
    public string? LocationId { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        SquareQuery.From(null)
            .Add("cursor", Cursor)
            .Add("states", States)
            .Add("location_id", LocationId)
            .Values;
}
