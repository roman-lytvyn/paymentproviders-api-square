using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a single physical count, inventory, adjustment, or transfer that is part of the history of inventory changes for a particular CatalogObject instance.</summary>
public class InventoryChange
{
    /// <summary>Indicates how the inventory change is applied. See InventoryChangeType for all possible values. See InventoryChangeType for possible values</summary>
    /// <seealso cref="InventoryChangeType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>Contains details about the physical count when <c>type</c> is <c>PHYSICAL_COUNT</c>, and is unset for all other change types.</summary>
    [JsonProperty("physical_count")]
    public InventoryPhysicalCount? PhysicalCount { get; set; }

    /// <summary>Contains details about the inventory adjustment when <c>type</c> is <c>ADJUSTMENT</c>, and is unset for all other change types.</summary>
    [JsonProperty("adjustment")]
    public InventoryAdjustment? Adjustment { get; set; }

    /// <summary>The CatalogMeasurementUnit object representing the catalog measurement unit associated with the inventory change.</summary>
    [JsonProperty("measurement_unit")]
    public CatalogMeasurementUnit? MeasurementUnit { get; set; }

    /// <summary>The ID of the CatalogMeasurementUnit object representing the catalog measurement unit associated with the inventory change.</summary>
    [JsonProperty("measurement_unit_id")]
    public string? MeasurementUnitId { get; set; }
}
