using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Filter for <c>Order</c> objects based on whether their <c>CREATED_AT</c>, <c>CLOSED_AT</c>, or <c>UPDATED_AT</c> timestamps fall within a specified time range. You can specify the time range and which timestamp to filter for. You can filter for only one time range at a time. For each time range, the start time and end time are inclusive. If the end time is absent, it defaults to the time of the first request for the cursor. __Important:__ If you use the <c>DateTimeFilter</c> in a <c>SearchOrders</c> query, you must set the <c>sort_field</c> in OrdersSort to the same field you filter for. For example, if you set the <c>CLOSED_AT</c> field in <c>DateTimeFilter</c>, you must set the <c>sort_field</c> in <c>SearchOrdersSort</c> to <c>CLOSED_AT</c>. Otherwise, <c>SearchOrders</c> throws an error. Learn more about filtering orders by time range.</summary>
public class SearchOrdersDateTimeFilter
{
    /// <summary>The time range for filtering on the <c>created_at</c> timestamp. If you use this value, you must set the <c>sort_field</c> in the <c>OrdersSearchSort</c> object to <c>CREATED_AT</c>.</summary>
    [JsonProperty("created_at")]
    public TimeRange? CreatedAt { get; set; }

    /// <summary>The time range for filtering on the <c>updated_at</c> timestamp. If you use this value, you must set the <c>sort_field</c> in the <c>OrdersSearchSort</c> object to <c>UPDATED_AT</c>.</summary>
    [JsonProperty("updated_at")]
    public TimeRange? UpdatedAt { get; set; }

    /// <summary>The time range for filtering on the <c>closed_at</c> timestamp. If you use this value, you must set the <c>sort_field</c> in the <c>OrdersSearchSort</c> object to <c>CLOSED_AT</c>.</summary>
    [JsonProperty("closed_at")]
    public TimeRange? ClosedAt { get; set; }
}
