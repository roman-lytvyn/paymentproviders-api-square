using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Additional details about <c>WALLET</c> type payments. Contains only non-confidential information.</summary>
public class DigitalWalletDetails
{
    /// <summary>The status of the <c>WALLET</c> payment. The status can be <c>AUTHORIZED</c>, <c>CAPTURED</c>, <c>VOIDED</c>, or <c>FAILED</c>.</summary>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>The brand used for the <c>WALLET</c> payment. The brand can be <c>CASH_APP</c>, <c>PAYPAY</c>, <c>ALIPAY</c>, <c>RAKUTEN_PAY</c>, <c>AU_PAY</c>, <c>D_BARAI</c>, <c>MERPAY</c>, <c>WECHAT_PAY</c>, <c>LIGHTNING</c> or <c>UNKNOWN</c>.</summary>
    [JsonProperty("brand")]
    public string? Brand { get; set; }

    /// <summary>Brand-specific details for payments with the <c>brand</c> of <c>CASH_APP</c>.</summary>
    [JsonProperty("cash_app_details")]
    public CashAppDetails? CashAppDetails { get; set; }

    /// <summary>Brand-specific details for payments with the <c>brand</c> of <c>LIGHTNING</c>.</summary>
    [JsonProperty("lightning_details")]
    public LightningDetails? LightningDetails { get; set; }

    /// <summary>Information about errors encountered during the payment.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
