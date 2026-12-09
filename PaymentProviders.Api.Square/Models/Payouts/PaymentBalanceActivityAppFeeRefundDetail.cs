using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class PaymentBalanceActivityAppFeeRefundDetail
{
    /// <summary>The ID of the payment associated with this activity.</summary>
    [JsonProperty("payment_id")]
    public string? PaymentId { get; set; }

    /// <summary>The ID of the refund associated with this activity.</summary>
    [JsonProperty("refund_id")]
    public string? RefundId { get; set; }

    /// <summary>The ID of the location of the merchant associated with the payment refund activity</summary>
    [JsonProperty("location_id")]
    public string? LocationId { get; set; }
}
