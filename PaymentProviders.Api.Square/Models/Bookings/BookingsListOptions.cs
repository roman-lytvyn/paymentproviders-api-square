using System.Collections.Generic;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Optional query parameters of <c>Bookings.ListAsync</c>.</summary>
public class BookingsListOptions
{
    /// <summary>The maximum number of results per page to return in a paged response.</summary>
    public long? Limit { get; set; }

    /// <summary>The pagination cursor from the preceding response to return the next page of the results. Do not set this when retrieving the first page of the results.</summary>
    public string? Cursor { get; set; }

    /// <summary>The customer for whom to retrieve bookings. If this is not set, bookings for all customers are retrieved.</summary>
    public string? CustomerId { get; set; }

    /// <summary>The team member for whom to retrieve bookings. If this is not set, bookings of all members are retrieved.</summary>
    public string? TeamMemberId { get; set; }

    /// <summary>The location for which to retrieve bookings. If this is not set, all locations' bookings are retrieved.</summary>
    public string? LocationId { get; set; }

    /// <summary>The RFC 3339 timestamp specifying the earliest of the start time. If this is not set, the current time is used.</summary>
    public string? StartAtMin { get; set; }

    /// <summary>The RFC 3339 timestamp specifying the latest of the start time. If this is not set, the time of 31 days after <c>start_at_min</c> is used.</summary>
    public string? StartAtMax { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        SquareQuery.From(null)
            .Add("limit", Limit)
            .Add("cursor", Cursor)
            .Add("customer_id", CustomerId)
            .Add("team_member_id", TeamMemberId)
            .Add("location_id", LocationId)
            .Add("start_at_min", StartAtMin)
            .Add("start_at_max", StartAtMax)
            .Values;
}
