using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents an AdjustLoyaltyPoints request.</summary>
public class AdjustLoyaltyPointsRequest
{
    /// <summary>A unique string that identifies this <c>AdjustLoyaltyPoints</c> request. Keys can be any valid string, but must be unique for every request.</summary>
    [JsonProperty("idempotency_key")]
    public string? IdempotencyKey { get; set; }

    /// <summary>The points to add or subtract and the reason for the adjustment. To add points, specify a positive integer. To subtract points, specify a negative integer.</summary>
    [JsonProperty("adjust_points")]
    public LoyaltyEventAdjustPoints? AdjustPoints { get; set; }

    /// <summary>Indicates whether to allow a negative adjustment to result in a negative balance. If <c>true</c>, a negative balance is allowed when subtracting points. If <c>false</c>, Square returns a <c>BAD_REQUEST</c> error when subtracting the specified number of points would result in a negative balance. The default value is <c>false</c>.</summary>
    [JsonProperty("allow_negative_balance")]
    public bool? AllowNegativeBalance { get; set; }
}
