using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Additional details about <c>WALLET</c> type payments with the <c>brand</c> of <c>LIGHTNING</c>.</summary>
public class LightningDetails
{
    /// <summary>Payment URL for the lightning payment, a.k.a. the invoice.</summary>
    [JsonProperty("payment_url")]
    public string? PaymentUrl { get; set; }
}
