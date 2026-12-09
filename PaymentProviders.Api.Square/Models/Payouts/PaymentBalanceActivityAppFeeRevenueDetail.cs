using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class PaymentBalanceActivityAppFeeRevenueDetail
{
    /// <summary>The ID of the payment associated with this activity.</summary>
    [JsonProperty("payment_id")]
    public string? PaymentId { get; set; }

    /// <summary>The ID of the location of the merchant associated with the payment activity</summary>
    [JsonProperty("location_id")]
    public string? LocationId { get; set; }
}
