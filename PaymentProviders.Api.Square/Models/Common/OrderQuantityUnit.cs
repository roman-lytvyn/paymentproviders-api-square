using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Contains the measurement unit for a quantity and a precision that specifies the number of digits after the decimal point for decimal quantities.</summary>
public class OrderQuantityUnit
{
    /// <summary>A MeasurementUnit that represents the unit of measure for the quantity.</summary>
    [JsonProperty("measurement_unit")]
    public MeasurementUnit? MeasurementUnit { get; set; }

    /// <summary>For non-integer quantities, represents the number of digits after the decimal point that are recorded for this quantity. For example, a precision of 1 allows quantities such as <c>"1.0"</c> and <c>"1.1"</c>, but not <c>"1.01"</c>. Min: 0. Max: 5.</summary>
    [JsonProperty("precision")]
    public long? Precision { get; set; }

    /// <summary>The catalog object ID referencing the CatalogMeasurementUnit. This field is set when this is a catalog-backed measurement unit.</summary>
    [JsonProperty("catalog_object_id")]
    public string? CatalogObjectId { get; set; }

    /// <summary>The version of the catalog object that this measurement unit references. This field is set when this is a catalog-backed measurement unit.</summary>
    [JsonProperty("catalog_version")]
    public long? CatalogVersion { get; set; }
}
