using System.Collections.Generic;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Optional query parameters of <c>GiftCardActivities.ListAsync</c>.</summary>
public class GiftCardActivitiesListOptions
{
    /// <summary>If a gift card ID is provided, the endpoint returns activities related to the specified gift card. Otherwise, the endpoint returns all gift card activities for the seller.</summary>
    public string? GiftCardId { get; set; }

    /// <summary>If a type is provided, the endpoint returns gift card activities of the specified type. Otherwise, the endpoint returns all types of gift card activities.</summary>
    public string? Type { get; set; }

    /// <summary>If a location ID is provided, the endpoint returns gift card activities for the specified location. Otherwise, the endpoint returns gift card activities for all locations.</summary>
    public string? LocationId { get; set; }

    /// <summary>The timestamp for the beginning of the reporting period, in RFC 3339 format. This start time is inclusive. The default value is the current time minus one year.</summary>
    public string? BeginTime { get; set; }

    /// <summary>The timestamp for the end of the reporting period, in RFC 3339 format. This end time is inclusive. The default value is the current time.</summary>
    public string? EndTime { get; set; }

    /// <summary>If a limit is provided, the endpoint returns the specified number of results (or fewer) per page. The maximum value is 100. The default value is 50. For more information, see Pagination.</summary>
    public long? Limit { get; set; }

    /// <summary>A pagination cursor returned by a previous call to this endpoint. Provide this cursor to retrieve the next set of results for the original query. If a cursor is not provided, the endpoint returns the first page of the results. For more information, see Pagination.</summary>
    public string? Cursor { get; set; }

    /// <summary>The order in which the endpoint returns the activities, based on <c>created_at</c>. - <c>ASC</c> - Oldest to newest. - <c>DESC</c> - Newest to oldest (default).</summary>
    public string? SortOrder { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        SquareQuery.From(null)
            .Add("gift_card_id", GiftCardId)
            .Add("type", Type)
            .Add("location_id", LocationId)
            .Add("begin_time", BeginTime)
            .Add("end_time", EndTime)
            .Add("limit", Limit)
            .Add("cursor", Cursor)
            .Add("sort_order", SortOrder)
            .Values;
}
