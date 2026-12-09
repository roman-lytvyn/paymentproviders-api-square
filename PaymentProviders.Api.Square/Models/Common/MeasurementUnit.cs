using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a unit of measurement to use with a quantity, such as ounces or inches. Exactly one of the following fields are required: <c>custom_unit</c>, <c>area_unit</c>, <c>length_unit</c>, <c>volume_unit</c>, and <c>weight_unit</c>.</summary>
public class MeasurementUnit
{
    /// <summary>A custom unit of measurement defined by the seller using the Point of Sale app or ad-hoc as an order line item.</summary>
    [JsonProperty("custom_unit")]
    public MeasurementUnitCustom? CustomUnit { get; set; }

    /// <summary>Represents a standard area unit. See MeasurementUnitArea for possible values</summary>
    /// <seealso cref="MeasurementUnitArea"/>
    [JsonProperty("area_unit")]
    public string? AreaUnit { get; set; }

    /// <summary>Represents a standard length unit. See MeasurementUnitLength for possible values</summary>
    /// <seealso cref="MeasurementUnitLength"/>
    [JsonProperty("length_unit")]
    public string? LengthUnit { get; set; }

    /// <summary>Represents a standard volume unit. See MeasurementUnitVolume for possible values</summary>
    /// <seealso cref="MeasurementUnitVolume"/>
    [JsonProperty("volume_unit")]
    public string? VolumeUnit { get; set; }

    /// <summary>Represents a standard unit of weight or mass. See MeasurementUnitWeight for possible values</summary>
    /// <seealso cref="MeasurementUnitWeight"/>
    [JsonProperty("weight_unit")]
    public string? WeightUnit { get; set; }

    /// <summary>Reserved for API integrations that lack the ability to specify a real measurement unit See MeasurementUnitGeneric for possible values</summary>
    [JsonProperty("generic_unit")]
    public string? GenericUnit { get; set; }

    /// <summary>Represents a standard unit of time. See MeasurementUnitTime for possible values</summary>
    /// <seealso cref="MeasurementUnitTime"/>
    [JsonProperty("time_unit")]
    public string? TimeUnit { get; set; }

    /// <summary>Represents the type of the measurement unit. See MeasurementUnitUnitType for possible values</summary>
    /// <seealso cref="MeasurementUnitUnitType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }
}
