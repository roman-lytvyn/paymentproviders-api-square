using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Identifies a standard or custom inventory adjustment reason.</summary>
public class InventoryAdjustmentReasonId
{
    /// <summary>The adjustment reason type. See Type for possible values</summary>
    /// <seealso cref="InventoryAdjustmentReasonIdType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>The Square-generated ID of the custom adjustment reason. This field is only set when <c>type</c> is <c>CUSTOM</c>.</summary>
    [JsonProperty("custom_reason_id")]
    public string? CustomReasonId { get; set; }
}
