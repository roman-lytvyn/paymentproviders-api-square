using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class PaymentBalanceActivityDepositFeeReversedDetail
{
    /// <summary>The ID of the payout that triggered this deposit fee activity.</summary>
    [JsonProperty("payout_id")]
    public string? PayoutId { get; set; }
}
