using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>An item variation, representing a product for sale, in the Catalog object model. Each item must have at least one item variation and can have at most 250 item variations. An item variation can be sellable, stockable, or both if it has a unit of measure for its count for the sold number of the variation, the stocked number of the variation, or both. For example, when a variation representing wine is stocked and sold by the bottle, the variation is both stockable and sellable. But when a variation of the wine is sold by the glass, the sold units cannot be used as a measure of the stocked units. This by-the-glass variation is sellable, but not stockable. To accurately keep track of the wine's inventory count at any time, the sellable count must be converted to stockable count. Typically, the seller defines this unit conversion. For example, 1 bottle equals 5 glasses. The Square API exposes the <c>stockable_conversion</c> property on the variation to specify the conversion. Thus, when two glasses of the wine are sold, the sellable count decreases by 2, and the stockable count automatically decreases by 0.4 bottle according to the conversion.</summary>
public class CatalogItemVariation
{
    /// <summary>The ID of the <c>CatalogItem</c> associated with this item variation.</summary>
    [JsonProperty("item_id")]
    public string? ItemId { get; set; }

    /// <summary>The item variation's name. This is a searchable attribute for use in applicable query filters. Its value has a maximum length of 255 Unicode code points. However, when the parent item uses item options, this attribute is auto-generated, read-only, and can be longer than 255 Unicode code points.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The item variation's SKU, if any. This is a searchable attribute for use in applicable query filters.</summary>
    [JsonProperty("sku")]
    public string? Sku { get; set; }

    /// <summary>The universal product code (UPC) of the item variation, if any. This is a searchable attribute for use in applicable query filters. The value of this attribute should be a number of 12-14 digits long. This restriction is enforced on the Square Seller Dashboard, Square Point of Sale or Retail Point of Sale apps, where this attribute shows in the GTIN field. If a non-compliant UPC value is assigned to this attribute using the API, the value is not editable on the Seller Dashboard, Square Point of Sale or Retail Point of Sale apps unless it is updated to fit the expected format.</summary>
    [JsonProperty("upc")]
    public string? Upc { get; set; }

    /// <summary>The order in which this item variation should be displayed. This value is read-only. On writes, the ordinal for each item variation within a parent <c>CatalogItem</c> is set according to the item variations's position. On reads, the value is not guaranteed to be sequential or unique.</summary>
    [JsonProperty("ordinal")]
    public long? Ordinal { get; set; }

    /// <summary>Indicates whether the item variation's price is fixed or determined at the time of sale. See CatalogPricingType for possible values</summary>
    /// <seealso cref="CatalogPricingType"/>
    [JsonProperty("pricing_type")]
    public string? PricingType { get; set; }

    /// <summary>The item variation's price, if fixed pricing is used.</summary>
    [JsonProperty("price_money")]
    public Money? PriceMoney { get; set; }

    /// <summary>Per-location price and inventory overrides.</summary>
    [JsonProperty("location_overrides")]
    public List<ItemVariationLocationOverrides>? LocationOverrides { get; set; }

    /// <summary>If <c>true</c>, inventory tracking is active for the variation at all locations by default. This value can be overridden for specific locations using <c>ItemVariationLocationOverrides.track_inventory</c>. If unset at both levels, inventory tracking is disabled.</summary>
    [JsonProperty("track_inventory")]
    public bool? TrackInventory { get; set; }

    /// <summary>Indicates whether the item variation displays an alert when its inventory quantity is less than or equal to its <c>inventory_alert_threshold</c>. Deprecated because this field has never been global. See InventoryAlertType for possible values</summary>
    /// <seealso cref="InventoryAlertType"/>
    [JsonProperty("inventory_alert_type")]
    public string? InventoryAlertType { get; set; }

    /// <summary>If the inventory quantity for the variation is less than or equal to this value and <c>inventory_alert_type</c> is <c>LOW_QUANTITY</c>, the variation displays an alert in the merchant dashboard. This value is always an integer. Deprecated because this field has never been global.</summary>
    [JsonProperty("inventory_alert_threshold")]
    public long? InventoryAlertThreshold { get; set; }

    /// <summary>Arbitrary user metadata to associate with the item variation. This attribute value length is of Unicode code points.</summary>
    [JsonProperty("user_data")]
    public string? UserData { get; set; }

    /// <summary>If the <c>CatalogItem</c> that owns this item variation is of type <c>APPOINTMENTS_SERVICE</c>, then this is the duration of the service in milliseconds. For example, a 30 minute appointment would have the value <c>1800000</c>, which is equal to 30 (minutes) * 60 (seconds per minute) * 1000 (milliseconds per second).</summary>
    [JsonProperty("service_duration")]
    public long? ServiceDuration { get; set; }

    /// <summary>If the <c>CatalogItem</c> that owns this item variation is of type <c>APPOINTMENTS_SERVICE</c>, a bool representing whether this service is available for booking.</summary>
    [JsonProperty("available_for_booking")]
    public bool? AvailableForBooking { get; set; }

    /// <summary>List of item option values associated with this item variation. Listed in the same order as the item options of the parent item.</summary>
    [JsonProperty("item_option_values")]
    public List<CatalogItemOptionValueForItemVariation>? ItemOptionValues { get; set; }

    /// <summary>ID of the ‘CatalogMeasurementUnit’ that is used to measure the quantity sold of this item variation. If left unset, the item will be sold in whole quantities.</summary>
    [JsonProperty("measurement_unit_id")]
    public string? MeasurementUnitId { get; set; }

    /// <summary>Whether this variation can be sold. The inventory count of a sellable variation indicates the number of units available for sale. When a variation is both stockable and sellable, its sellable inventory count can be smaller than or equal to its stockable count.</summary>
    [JsonProperty("sellable")]
    public bool? Sellable { get; set; }

    /// <summary>Whether stock is counted directly on this variation (TRUE) or only on its components (FALSE). When a variation is both stockable and sellable, the inventory count of a stockable variation keeps track of the number of units of this variation in stock and is not an indicator of the number of units of the variation that can be sold.</summary>
    [JsonProperty("stockable")]
    public bool? Stockable { get; set; }

    /// <summary>The IDs of images associated with this <c>CatalogItemVariation</c> instance. These images will be shown to customers in Square Online Store.</summary>
    [JsonProperty("image_ids")]
    public List<string>? ImageIds { get; set; }

    /// <summary>Tokens of employees that can perform the service represented by this variation. Only valid for variations of type <c>APPOINTMENTS_SERVICE</c>.</summary>
    [JsonProperty("team_member_ids")]
    public List<string>? TeamMemberIds { get; set; }

    /// <summary>The unit conversion rule, as prescribed by the CatalogStockConversion type, that describes how this non-stockable (i.e., sellable/receivable) item variation is converted to/from the stockable item variation sharing the same parent item. With the stock conversion, you can accurately track inventory when an item variation is sold in one unit, but stocked in another unit.</summary>
    [JsonProperty("stockable_conversion")]
    public CatalogStockConversion? StockableConversion { get; set; }

    /// <summary>(Optional) Name that the restaurant wants to display to their kitchen workers instead of the customer-facing name. e.g., customer name might be "Mega-Jumbo Triplesized" and the kitchen name is "Large container"</summary>
    [JsonProperty("kitchen_name")]
    public string? KitchenName { get; set; }

    /// <summary>Details of the vendor this product is purchased from. This field can be set only if the seller has an active subscription to either Square for Retail Premium or Square for Restaurants Premium.</summary>
    [JsonProperty("vendor_information")]
    public List<CatalogItemVariationVendorInformation>? VendorInformation { get; set; }
}
