using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>A lightweight description of an order that is returned when <c>returned_entries</c> is <c>true</c> on a SearchOrdersRequest.</summary>
public class OrderEntry
{
    /// <summary>The ID of the order.</summary>
    [JsonProperty("order_id")]
    public string? OrderId { get; set; }

    /// <summary>The version number, which is incremented each time an update is committed to the order. Orders that were not created through the API do not include a version number and therefore cannot be updated. Read more about working with versions.</summary>
    [JsonProperty("version")]
    public long? Version { get; set; }

    /// <summary>The location ID the order belongs to.</summary>
    [JsonProperty("location_id")]
    public string? LocationId { get; set; }
}
