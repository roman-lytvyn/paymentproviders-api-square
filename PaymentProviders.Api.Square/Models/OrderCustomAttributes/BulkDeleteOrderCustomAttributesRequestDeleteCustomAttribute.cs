using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents one delete within the bulk operation.</summary>
public class BulkDeleteOrderCustomAttributesRequestDeleteCustomAttribute
{
    /// <summary>The key of the custom attribute to delete. This key must match the key of an existing custom attribute definition.</summary>
    [JsonProperty("key")]
    public string? Key { get; set; }

    /// <summary>The ID of the target order.</summary>
    [JsonProperty("order_id")]
    public string? OrderId { get; set; }
}
