using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class PaymentBalanceActivitySquareCapitalReversedPaymentDetail
{
    /// <summary>The ID of the payment associated with this activity.</summary>
    [JsonProperty("payment_id")]
    public string? PaymentId { get; set; }
}
