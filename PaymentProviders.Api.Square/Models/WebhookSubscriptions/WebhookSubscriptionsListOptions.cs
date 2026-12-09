using System.Collections.Generic;
using PaymentProviders.Api.Square.Transport;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Optional query parameters of <c>WebhookSubscriptions.ListAsync</c>.</summary>
public class WebhookSubscriptionsListOptions
{
    /// <summary>A pagination cursor returned by a previous call to this endpoint. Provide this to retrieve the next set of results for your original query. For more information, see Pagination.</summary>
    public string? Cursor { get; set; }

    /// <summary>Includes disabled Subscriptions. By default, all enabled Subscriptions are returned.</summary>
    public bool? IncludeDisabled { get; set; }

    /// <summary>Sorts the returned list by when the Subscription was created with the specified order. This field defaults to ASC.</summary>
    /// <seealso cref="SortOrder"/>
    public string? SortOrder { get; set; }

    /// <summary>The maximum number of results to be returned in a single page. It is possible to receive fewer results than the specified limit on a given page. The default value of 100 is also the maximum allowed value. Default: 100</summary>
    public long? Limit { get; set; }

    internal IDictionary<string, object> ToQuery() =>
        SquareQuery.From(null)
            .Add("cursor", Cursor)
            .Add("include_disabled", IncludeDisabled)
            .Add("sort_order", SortOrder)
            .Add("limit", Limit)
            .Values;
}
