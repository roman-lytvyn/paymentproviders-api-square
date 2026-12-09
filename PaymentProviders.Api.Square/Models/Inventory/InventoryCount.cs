using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents Square-estimated quantity of items in a particular state at a particular seller location based on the known history of physical counts and inventory adjustments. The absence of an inventory count indicates that the catalog object hasn't interacted with the given inventory state at the given location.</summary>
public class InventoryCount
{
    /// <summary>The Square-generated ID of the CatalogObject being tracked.</summary>
    [JsonProperty("catalog_object_id")]
    public string? CatalogObjectId { get; set; }

    /// <summary>The type of the CatalogObject being tracked. The Inventory API supports setting and reading the <c>"catalog_object_type": "ITEM_VARIATION"</c> field value. In addition, it can also read the <c>"catalog_object_type": "ITEM"</c> field value that is set by the Square Restaurants app.</summary>
    [JsonProperty("catalog_object_type")]
    public string? CatalogObjectType { get; set; }

    /// <summary>The current inventory state for the related quantity of items. See InventoryState for possible values</summary>
    /// <seealso cref="InventoryState"/>
    [JsonProperty("state")]
    public string? State { get; set; }

    /// <summary>The Square-generated ID of the Location where the related quantity of items is being tracked.</summary>
    [JsonProperty("location_id")]
    public string? LocationId { get; set; }

    /// <summary>The number of items affected by the estimated count as a decimal string. Can support up to 5 digits after the decimal point.</summary>
    [JsonProperty("quantity")]
    public string? Quantity { get; set; }

    /// <summary>An RFC 3339-formatted timestamp that indicates when the most recent physical count or adjustment affecting the estimated count is received.</summary>
    [JsonProperty("calculated_at")]
    public string? CalculatedAt { get; set; }

    /// <summary>Whether the inventory count is for composed variation (TRUE) or not (FALSE). If true, the inventory count will not be present in the response of any of these endpoints: BatchChangeInventory, BatchRetrieveInventoryChanges, BatchRetrieveInventoryCounts, and RetrieveInventoryChanges.</summary>
    [JsonProperty("is_estimated")]
    public bool? IsEstimated { get; set; }
}
