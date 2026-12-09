using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents the unit used to measure a <c>CatalogItemVariation</c> and specifies the precision for decimal quantities.</summary>
public class CatalogMeasurementUnit
{
    /// <summary>Indicates the unit used to measure the quantity of a catalog item variation.</summary>
    [JsonProperty("measurement_unit")]
    public MeasurementUnit? MeasurementUnit { get; set; }

    /// <summary>An integer between 0 and 5 that represents the maximum number of positions allowed after the decimal in quantities measured with this unit. For example: - if the precision is 0, the quantity can be 1, 2, 3, etc. - if the precision is 1, the quantity can be 0.1, 0.2, etc. - if the precision is 2, the quantity can be 0.01, 0.12, etc. Default: 3</summary>
    [JsonProperty("precision")]
    public long? Precision { get; set; }
}
