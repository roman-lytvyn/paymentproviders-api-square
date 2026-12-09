using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines input parameters in a request to the SearchSubscriptions endpoint.</summary>
public class SearchSubscriptionsRequest
{
    /// <summary>When the total number of resulting subscriptions exceeds the limit of a paged response, specify the cursor returned from a preceding response here to fetch the next set of results. If the cursor is unset, the response contains the last page of the results. For more information, see Pagination.</summary>
    [JsonProperty("cursor")]
    public string? Cursor { get; set; }

    /// <summary>The upper limit on the number of subscriptions to return in a paged response.</summary>
    [JsonProperty("limit")]
    public long? Limit { get; set; }

    /// <summary>A subscription query consisting of specified filtering conditions. If this <c>query</c> field is unspecified, the <c>SearchSubscriptions</c> call will return all subscriptions.</summary>
    [JsonProperty("query")]
    public SearchSubscriptionsQuery? Query { get; set; }

    /// <summary>An option to include related information in the response. The supported values are: - <c>actions</c>: to include scheduled actions on the targeted subscriptions.</summary>
    [JsonProperty("include")]
    public List<string>? Include { get; set; }
}
