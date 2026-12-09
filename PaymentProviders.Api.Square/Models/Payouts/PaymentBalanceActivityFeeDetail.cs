using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class PaymentBalanceActivityFeeDetail
{
    /// <summary>The ID of the payment associated with this activity This will only be populated when a principal LedgerEntryToken is also populated. If the fee is independent (there is no principal LedgerEntryToken) then this will likely not be populated.</summary>
    [JsonProperty("payment_id")]
    public string? PaymentId { get; set; }
}
