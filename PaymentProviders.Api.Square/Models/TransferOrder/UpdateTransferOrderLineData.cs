using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a line item update in a transfer order</summary>
public class UpdateTransferOrderLineData
{
    /// <summary>Line item id being updated. Required for updating/removing existing line items, but should not be set for new line items.</summary>
    [JsonProperty("uid")]
    public string? Uid { get; set; }

    /// <summary>Catalog item variation being transferred Required for new line items, but otherwise is not updatable.</summary>
    [JsonProperty("item_variation_id")]
    public string? ItemVariationId { get; set; }

    /// <summary>Total quantity ordered</summary>
    [JsonProperty("quantity_ordered")]
    public string? QuantityOrdered { get; set; }

    /// <summary>Flag to remove the line item during update. Must include <c>uid</c> in removal request</summary>
    [JsonProperty("remove")]
    public bool? Remove { get; set; }
}
