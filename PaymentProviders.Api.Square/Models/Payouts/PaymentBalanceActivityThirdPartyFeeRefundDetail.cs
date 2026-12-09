using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class PaymentBalanceActivityThirdPartyFeeRefundDetail
{
    /// <summary>The ID of the payment associated with this activity.</summary>
    [JsonProperty("payment_id")]
    public string? PaymentId { get; set; }

    /// <summary>The public refund id associated with this activity.</summary>
    [JsonProperty("refund_id")]
    public string? RefundId { get; set; }
}
