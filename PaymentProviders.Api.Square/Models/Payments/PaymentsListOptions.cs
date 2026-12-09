using System.Collections.Generic;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Optional query parameters of <c>Payments.ListAsync</c>.</summary>
public class PaymentsListOptions
{
    /// <summary>Indicates the start of the time range to retrieve payments for, in RFC 3339 format. The range is determined using the <c>created_at</c> field for each Payment. Inclusive. Default: The current time minus one year.</summary>
    public string? BeginTime { get; set; }

    /// <summary>Indicates the end of the time range to retrieve payments for, in RFC 3339 format. The range is determined using the <c>created_at</c> field for each Payment. Default: The current time.</summary>
    public string? EndTime { get; set; }

    /// <summary>The order in which results are listed by <c>ListPaymentsRequest.sort_field</c>: - <c>ASC</c> - Oldest to newest. - <c>DESC</c> - Newest to oldest (default).</summary>
    public string? SortOrder { get; set; }

    /// <summary>A pagination cursor returned by a previous call to this endpoint. Provide this cursor to retrieve the next set of results for the original query. For more information, see Pagination.</summary>
    public string? Cursor { get; set; }

    /// <summary>Limit results to the location supplied. By default, results are returned for the default (main) location associated with the seller.</summary>
    public string? LocationId { get; set; }

    /// <summary>The exact amount in the <c>total_money</c> for a payment.</summary>
    public long? Total { get; set; }

    /// <summary>The last four digits of a payment card.</summary>
    public string? Last4 { get; set; }

    /// <summary>The brand of the payment card (for example, VISA).</summary>
    public string? CardBrand { get; set; }

    /// <summary>The maximum number of results to be returned in a single page. It is possible to receive fewer results than the specified limit on a given page. The default value of 100 is also the maximum allowed value. If the provided value is greater than 100, it is ignored and the default value is used instead. Default: <c>100</c></summary>
    public long? Limit { get; set; }

    /// <summary>Whether the payment was taken offline or not.</summary>
    public bool? IsOfflinePayment { get; set; }

    /// <summary>Indicates the start of the time range for which to retrieve offline payments, in RFC 3339 format for timestamps. The range is determined using the <c>offline_payment_details.client_created_at</c> field for each Payment. If set, payments without a value set in <c>offline_payment_details.client_created_at</c> will not be returned. Default: The current time.</summary>
    public string? OfflineBeginTime { get; set; }

    /// <summary>Indicates the end of the time range for which to retrieve offline payments, in RFC 3339 format for timestamps. The range is determined using the <c>offline_payment_details.client_created_at</c> field for each Payment. If set, payments without a value set in <c>offline_payment_details.client_created_at</c> will not be returned. Default: The current time.</summary>
    public string? OfflineEndTime { get; set; }

    /// <summary>Indicates the start of the time range to retrieve payments for, in RFC 3339 format. The range is determined using the <c>updated_at</c> field for each Payment.</summary>
    public string? UpdatedAtBeginTime { get; set; }

    /// <summary>Indicates the end of the time range to retrieve payments for, in RFC 3339 format. The range is determined using the <c>updated_at</c> field for each Payment.</summary>
    public string? UpdatedAtEndTime { get; set; }

    /// <summary>The field used to sort results by. The default is <c>CREATED_AT</c>.</summary>
    /// <seealso cref="ListPaymentsRequestSortField"/>
    public string? SortField { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        SquareQuery.From(null)
            .Add("begin_time", BeginTime)
            .Add("end_time", EndTime)
            .Add("sort_order", SortOrder)
            .Add("cursor", Cursor)
            .Add("location_id", LocationId)
            .Add("total", Total)
            .Add("last_4", Last4)
            .Add("card_brand", CardBrand)
            .Add("limit", Limit)
            .Add("is_offline_payment", IsOfflinePayment)
            .Add("offline_begin_time", OfflineBeginTime)
            .Add("offline_end_time", OfflineEndTime)
            .Add("updated_at_begin_time", UpdatedAtBeginTime)
            .Add("updated_at_end_time", UpdatedAtEndTime)
            .Add("sort_field", SortField)
            .Values;
}
