using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>A simplified line item for goods receipts in transfer orders</summary>
public class TransferOrderGoodsReceiptLineItem
{
    /// <summary>The unique identifier of the Transfer Order line being received</summary>
    [JsonProperty("transfer_order_line_uid")]
    public string? TransferOrderLineUid { get; set; }

    /// <summary>The quantity received for this line item as a decimal string (e.g. "10.5"). These items will be added to the destination Location's inventory with InventoryState of IN_STOCK.</summary>
    [JsonProperty("quantity_received")]
    public string? QuantityReceived { get; set; }

    /// <summary>The quantity that was damaged during shipping/handling as a decimal string (e.g. "1.5"). These items will be added to the destination Location's inventory with InventoryState of WASTE.</summary>
    [JsonProperty("quantity_damaged")]
    public string? QuantityDamaged { get; set; }

    /// <summary>The quantity that was canceled during shipping/handling as a decimal string (e.g. "1.5"). These will be immediately added to inventory in the source location.</summary>
    [JsonProperty("quantity_canceled")]
    public string? QuantityCanceled { get; set; }
}
