using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Data for creating a new transfer order line item. Each line item specifies a CatalogItemVariation and quantity to transfer.</summary>
public class CreateTransferOrderLineData
{
    /// <summary>ID of the CatalogItemVariation to transfer. Must reference a valid item variation in the Catalog. The item variation must be: - Active and available for sale - Enabled for inventory tracking - Available at the source location</summary>
    [JsonProperty("item_variation_id")]
    public string? ItemVariationId { get; set; }

    /// <summary>Total quantity ordered</summary>
    [JsonProperty("quantity_ordered")]
    public string? QuantityOrdered { get; set; }
}
