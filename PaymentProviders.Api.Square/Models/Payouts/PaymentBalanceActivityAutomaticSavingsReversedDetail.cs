using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class PaymentBalanceActivityAutomaticSavingsReversedDetail
{
    /// <summary>The ID of the payment associated with this activity.</summary>
    [JsonProperty("payment_id")]
    public string? PaymentId { get; set; }

    /// <summary>The ID of the payout associated with this activity.</summary>
    [JsonProperty("payout_id")]
    public string? PayoutId { get; set; }
}
