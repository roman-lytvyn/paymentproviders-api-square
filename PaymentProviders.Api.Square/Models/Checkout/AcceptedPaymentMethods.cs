using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class AcceptedPaymentMethods
{
    /// <summary>Whether Apple Pay is accepted at checkout.</summary>
    [JsonProperty("apple_pay")]
    public bool? ApplePay { get; set; }

    /// <summary>Whether Google Pay is accepted at checkout.</summary>
    [JsonProperty("google_pay")]
    public bool? GooglePay { get; set; }

    /// <summary>Whether Cash App Pay is accepted at checkout.</summary>
    [JsonProperty("cash_app_pay")]
    public bool? CashAppPay { get; set; }

    /// <summary>Whether Afterpay/Clearpay is accepted at checkout.</summary>
    [JsonProperty("afterpay_clearpay")]
    public bool? AfterpayClearpay { get; set; }

    /// <summary>Whether ACH bank transfer payments are accepted at checkout. When enabled, buyers can pay directly from their bank account via Plaid. This payment method is supported only for seller locations in the United States. When omitted from CreatePaymentLink, ACH is enabled for eligible one-time USD payments unless the seller has disabled ACH in their merchant settings. Set this field to false to disable ACH for the link. Existing links retain their saved setting when this field is omitted from an update.</summary>
    [JsonProperty("bank_account")]
    public bool? BankAccount { get; set; }
}
