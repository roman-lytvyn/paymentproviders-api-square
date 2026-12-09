using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Filtering criteria to use for a <c>SearchOrders</c> request. Multiple filters are ANDed together.</summary>
public class SearchOrdersFilter
{
    /// <summary>Filter by OrderState.</summary>
    [JsonProperty("state_filter")]
    public SearchOrdersStateFilter? StateFilter { get; set; }

    /// <summary>Filter for results within a time range. __Important:__ If you filter for orders by time range, you must set <c>SearchOrdersSort</c> to sort by the same field. Learn more about filtering orders by time range.</summary>
    [JsonProperty("date_time_filter")]
    public SearchOrdersDateTimeFilter? DateTimeFilter { get; set; }

    /// <summary>Filter by the fulfillment type or state.</summary>
    [JsonProperty("fulfillment_filter")]
    public SearchOrdersFulfillmentFilter? FulfillmentFilter { get; set; }

    /// <summary>Filter by the source of the order.</summary>
    [JsonProperty("source_filter")]
    public SearchOrdersSourceFilter? SourceFilter { get; set; }

    /// <summary>Filter by customers associated with the order.</summary>
    [JsonProperty("customer_filter")]
    public SearchOrdersCustomerFilter? CustomerFilter { get; set; }
}
