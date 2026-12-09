using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class PaymentBalanceActivityTaxOnFeeDetail
{
    /// <summary>The ID of the payment associated with this activity.</summary>
    [JsonProperty("payment_id")]
    public string? PaymentId { get; set; }

    /// <summary>The description of the tax rate being applied. For example: "GST", "HST".</summary>
    [JsonProperty("tax_rate_description")]
    public string? TaxRateDescription { get; set; }
}
