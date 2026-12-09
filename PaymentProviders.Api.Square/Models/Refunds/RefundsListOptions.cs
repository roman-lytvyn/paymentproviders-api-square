using System.Collections.Generic;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Optional query parameters of <c>Refunds.ListAsync</c>.</summary>
public class RefundsListOptions
{
    /// <summary>Indicates the start of the time range to retrieve each <c>PaymentRefund</c> for, in RFC 3339 format. The range is determined using the <c>created_at</c> field for each <c>PaymentRefund</c>. Default: The current time minus one year.</summary>
    public string? BeginTime { get; set; }

    /// <summary>Indicates the end of the time range to retrieve each <c>PaymentRefund</c> for, in RFC 3339 format. The range is determined using the <c>created_at</c> field for each <c>PaymentRefund</c>. Default: The current time.</summary>
    public string? EndTime { get; set; }

    /// <summary>The order in which results are listed by <c>PaymentRefund.created_at</c>: - <c>ASC</c> - Oldest to newest. - <c>DESC</c> - Newest to oldest (default).</summary>
    public string? SortOrder { get; set; }

    /// <summary>A pagination cursor returned by a previous call to this endpoint. Provide this cursor to retrieve the next set of results for the original query. For more information, see Pagination.</summary>
    public string? Cursor { get; set; }

    /// <summary>Limit results to the location supplied. By default, results are returned for all locations associated with the seller.</summary>
    public string? LocationId { get; set; }

    /// <summary>If provided, only refunds with the given status are returned. For a list of refund status values, see PaymentRefund. Default: If omitted, refunds are returned regardless of their status.</summary>
    public string? Status { get; set; }

    /// <summary>If provided, only returns refunds whose payments have the indicated source type. Current values include <c>CARD</c>, <c>BANK_ACCOUNT</c>, <c>WALLET</c>, <c>CASH</c>, and <c>EXTERNAL</c>. For information about these payment source types, see Take Payments. Default: If omitted, refunds are returned regardless of the source type.</summary>
    public string? SourceType { get; set; }

    /// <summary>The maximum number of results to be returned in a single page. It is possible to receive fewer results than the specified limit on a given page. If the supplied value is greater than 100, no more than 100 results are returned. Default: 100</summary>
    public long? Limit { get; set; }

    /// <summary>Indicates the start of the time range to retrieve each <c>PaymentRefund</c> for, in RFC 3339 format. The range is determined using the <c>updated_at</c> field for each <c>PaymentRefund</c>. Default: If omitted, the time range starts at <c>begin_time</c>.</summary>
    public string? UpdatedAtBeginTime { get; set; }

    /// <summary>Indicates the end of the time range to retrieve each <c>PaymentRefund</c> for, in RFC 3339 format. The range is determined using the <c>updated_at</c> field for each <c>PaymentRefund</c>. Default: The current time.</summary>
    public string? UpdatedAtEndTime { get; set; }

    /// <summary>The field used to sort results by. The default is <c>CREATED_AT</c>.</summary>
    /// <seealso cref="ListPaymentRefundsRequestSortField"/>
    public string? SortField { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        SquareQuery.From(null)
            .Add("begin_time", BeginTime)
            .Add("end_time", EndTime)
            .Add("sort_order", SortOrder)
            .Add("cursor", Cursor)
            .Add("location_id", LocationId)
            .Add("status", Status)
            .Add("source_type", SourceType)
            .Add("limit", Limit)
            .Add("updated_at_begin_time", UpdatedAtBeginTime)
            .Add("updated_at_end_time", UpdatedAtEndTime)
            .Add("sort_field", SortField)
            .Values;
}
