using System.Collections.Generic;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Optional query parameters of <c>Bookings.ListTeamMemberProfilesAsync</c>.</summary>
public class BookingsListTeamMemberProfilesOptions
{
    /// <summary>Indicates whether to include only bookable team members in the returned result (<c>true</c>) or not (<c>false</c>).</summary>
    public bool? BookableOnly { get; set; }

    /// <summary>The maximum number of results to return in a paged response.</summary>
    public long? Limit { get; set; }

    /// <summary>The pagination cursor from the preceding response to return the next page of the results. Do not set this when retrieving the first page of the results.</summary>
    public string? Cursor { get; set; }

    /// <summary>Indicates whether to include only team members enabled at the given location in the returned result.</summary>
    public string? LocationId { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        SquareQuery.From(null)
            .Add("bookable_only", BookableOnly)
            .Add("limit", Limit)
            .Add("cursor", Cursor)
            .Add("location_id", LocationId)
            .Values;
}
