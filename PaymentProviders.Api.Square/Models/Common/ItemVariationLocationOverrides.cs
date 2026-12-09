using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Price and inventory alerting overrides for a <c>CatalogItemVariation</c> at a specific <c>Location</c>.</summary>
public class ItemVariationLocationOverrides
{
    /// <summary>The ID of the <c>Location</c>. This can include locations that are deactivated.</summary>
    [JsonProperty("location_id")]
    public string? LocationId { get; set; }

    /// <summary>The price of the <c>CatalogItemVariation</c> at the given <c>Location</c>, or blank for variable pricing.</summary>
    [JsonProperty("price_money")]
    public Money? PriceMoney { get; set; }

    /// <summary>The pricing type (fixed or variable) for the <c>CatalogItemVariation</c> at the given <c>Location</c>. See CatalogPricingType for possible values</summary>
    /// <seealso cref="CatalogPricingType"/>
    [JsonProperty("pricing_type")]
    public string? PricingType { get; set; }

    /// <summary>Indicates whether inventory tracking is active for the <c>CatalogItemVariation</c> at this <c>Location</c>. When set, this value explicitly overrides the global <c>track_inventory</c> setting. When unset, the location should use the global value. If both global and location-level values are unset, inventory tracking is disabled.</summary>
    [JsonProperty("track_inventory")]
    public bool? TrackInventory { get; set; }

    /// <summary>Indicates whether the <c>CatalogItemVariation</c> displays an alert when its inventory quantity is less than or equal to its <c>inventory_alert_threshold</c>. See InventoryAlertType for possible values</summary>
    /// <seealso cref="InventoryAlertType"/>
    [JsonProperty("inventory_alert_type")]
    public string? InventoryAlertType { get; set; }

    /// <summary>If the inventory quantity for the variation is less than or equal to this value and <c>inventory_alert_type</c> is <c>LOW_QUANTITY</c>, the variation displays an alert in the merchant dashboard. This value is always an integer.</summary>
    [JsonProperty("inventory_alert_threshold")]
    public long? InventoryAlertThreshold { get; set; }

    /// <summary>Indicates whether the overridden item variation is sold out at the specified location. When inventory tracking is enabled on the item variation either globally or at the specified location, the item variation is automatically marked as sold out when its inventory count reaches zero. The seller can manually set the item variation as sold out even when the inventory count is greater than zero. Attempts by an application to set this attribute are ignored. Regardless how the sold-out status is set, applications should treat its inventory count as zero when this attribute value is <c>true</c>.</summary>
    [JsonProperty("sold_out")]
    public bool? SoldOut { get; set; }

    /// <summary>The seller-assigned timestamp, of the RFC 3339 format, to indicate when this sold-out variation becomes available again at the specified location. Attempts by an application to set this attribute are ignored. When the current time is later than this attribute value, the affected item variation is no longer sold out.</summary>
    [JsonProperty("sold_out_valid_until")]
    public string? SoldOutValidUntil { get; set; }
}
