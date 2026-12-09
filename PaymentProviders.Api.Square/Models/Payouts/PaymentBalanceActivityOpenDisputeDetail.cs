using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class PaymentBalanceActivityOpenDisputeDetail
{
    /// <summary>The ID of the payment associated with this activity.</summary>
    [JsonProperty("payment_id")]
    public string? PaymentId { get; set; }

    /// <summary>The ID of the dispute associated with this activity.</summary>
    [JsonProperty("dispute_id")]
    public string? DisputeId { get; set; }
}
