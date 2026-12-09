using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents the naming used for loyalty points.</summary>
public class LoyaltyProgramTerminology
{
    /// <summary>A singular unit for a point (for example, 1 point is called 1 star).</summary>
    [JsonProperty("one")]
    public string? One { get; set; }

    /// <summary>A plural unit for point (for example, 10 points is called 10 stars).</summary>
    [JsonProperty("other")]
    public string? Other { get; set; }
}
