using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>The range of a number value between the specified lower and upper bounds.</summary>
public class SquareRange
{
    /// <summary>The lower bound of the number range. At least one of <c>min</c> or <c>max</c> must be specified. If unspecified, the results will have no minimum value.</summary>
    [JsonProperty("min")]
    public string? Min { get; set; }

    /// <summary>The upper bound of the number range. At least one of <c>min</c> or <c>max</c> must be specified. If unspecified, the results will have no maximum value.</summary>
    [JsonProperty("max")]
    public string? Max { get; set; }
}
