using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a line item in a transfer order. Each line item tracks a specific CatalogItemVariation being transferred, including ordered quantities and receipt status.</summary>
public class TransferOrderLine
{
    /// <summary>Unique system-generated identifier for the line item. Provide when updating/removing a line via UpdateTransferOrder.</summary>
    [JsonProperty("uid")]
    public string? Uid { get; set; }

    /// <summary>The required identifier of the CatalogItemVariation being transferred. Must reference a valid catalog item variation that exists in the Catalog.</summary>
    [JsonProperty("item_variation_id")]
    public string? ItemVariationId { get; set; }

    /// <summary>Total quantity ordered, formatted as a decimal string (e.g. "10 or 10.0000"). Required to be a positive number. To remove a line item, set <c>remove</c> to <c>true</c> in UpdateTransferOrder.</summary>
    [JsonProperty("quantity_ordered")]
    public string? QuantityOrdered { get; set; }

    /// <summary>Calculated quantity of this line item's yet to be received stock. This is the difference between the total quantity ordered and the sum of quantities received, canceled, and damaged.</summary>
    [JsonProperty("quantity_pending")]
    public string? QuantityPending { get; set; }

    /// <summary>Quantity received at destination. These items are added to the destination Location's inventory with InventoryState of IN_STOCK. This field cannot be updated directly in Create/Update operations, instead use ReceiveTransferOrder.</summary>
    [JsonProperty("quantity_received")]
    public string? QuantityReceived { get; set; }

    /// <summary>Quantity received in damaged condition. These items are added to the destination Location's inventory with InventoryState of WASTE. This field cannot be updated directly in Create/Update operations, instead use ReceiveTransferOrder.</summary>
    [JsonProperty("quantity_damaged")]
    public string? QuantityDamaged { get; set; }

    /// <summary>Quantity that was canceled. These items will be immediately added to inventory in the source location. This field cannot be updated directly in Create/Update operations, instead use ReceiveTransferOrder or CancelTransferOrder.</summary>
    [JsonProperty("quantity_canceled")]
    public string? QuantityCanceled { get; set; }
}
