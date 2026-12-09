using System.Collections.Generic;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Optional query parameters of <c>Payouts.ListAsync</c>.</summary>
public class PayoutsListOptions
{
    /// <summary>The ID of the location for which to list the payouts. By default, payouts are returned for the default (main) location associated with the seller.</summary>
    public string? LocationId { get; set; }

    /// <summary>If provided, only payouts with the given status are returned.</summary>
    /// <seealso cref="PayoutStatus"/>
    public string? Status { get; set; }

    /// <summary>The timestamp for the beginning of the payout creation time, in RFC 3339 format. Inclusive. Default: The current time minus one year.</summary>
    public string? BeginTime { get; set; }

    /// <summary>The timestamp for the end of the payout creation time, in RFC 3339 format. Default: The current time.</summary>
    public string? EndTime { get; set; }

    /// <summary>The order in which payouts are listed.</summary>
    /// <seealso cref="SortOrder"/>
    public string? SortOrder { get; set; }

    /// <summary>A pagination cursor returned by a previous call to this endpoint. Provide this cursor to retrieve the next set of results for the original query. For more information, see Pagination. If request parameters change between requests, subsequent results may contain duplicates or missing records.</summary>
    public string? Cursor { get; set; }

    /// <summary>The maximum number of results to be returned in a single page. It is possible to receive fewer results than the specified limit on a given page. The default value of 100 is also the maximum allowed value. If the provided value is greater than 100, it is ignored and the default value is used instead. Default: <c>100</c></summary>
    public long? Limit { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        SquareQuery.From(null)
            .Add("location_id", LocationId)
            .Add("status", Status)
            .Add("begin_time", BeginTime)
            .Add("end_time", EndTime)
            .Add("sort_order", SortOrder)
            .Add("cursor", Cursor)
            .Add("limit", Limit)
            .Values;
}
