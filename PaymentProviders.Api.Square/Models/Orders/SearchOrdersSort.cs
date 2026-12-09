using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Sorting criteria for a <c>SearchOrders</c> request. Results can only be sorted by a timestamp field.</summary>
public class SearchOrdersSort
{
    /// <summary>The field to sort by. __Important:__ When using a DateTimeFilter, <c>sort_field</c> must match the timestamp field that the <c>DateTimeFilter</c> uses to filter. For example, if you set your <c>sort_field</c> to <c>CLOSED_AT</c> and you use a <c>DateTimeFilter</c>, your <c>DateTimeFilter</c> must filter for orders by their <c>CLOSED_AT</c> date. If this field does not match the timestamp field in <c>DateTimeFilter</c>, <c>SearchOrders</c> returns an error. Default: <c>CREATED_AT</c>. See SearchOrdersSortField for possible values</summary>
    /// <seealso cref="SearchOrdersSortField"/>
    [JsonProperty("sort_field")]
    public string? SortField { get; set; }

    /// <summary>The chronological order in which results are returned. Defaults to <c>DESC</c>. See SortOrder for possible values</summary>
    /// <seealso cref="SortOrder"/>
    [JsonProperty("sort_order")]
    public string? SortOrder { get; set; }
}
