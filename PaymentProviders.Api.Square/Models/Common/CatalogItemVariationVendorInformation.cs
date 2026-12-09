using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Information about the vendor of an item variation.</summary>
public class CatalogItemVariationVendorInformation
{
    /// <summary>ID of the Vendor linked to a default cost of this product. When the product is added to a purchase order, the default cost is pre-filled. This field is not validated. Clients should gracefully handle cases where the vendor_id does not match any existing vendor.</summary>
    [JsonProperty("vendor_id")]
    public string? VendorId { get; set; }

    /// <summary>Unique identifier of this product in the specified vendor's' inventory system. When the product is added to a purchase order, the vendor code is pre-filled based on the selected vendor.</summary>
    [JsonProperty("vendor_code")]
    public string? VendorCode { get; set; }

    /// <summary>The unit cost of the linked product, when purchased from the linked vendor.</summary>
    [JsonProperty("unit_cost_money")]
    public Money? UnitCostMoney { get; set; }
}
