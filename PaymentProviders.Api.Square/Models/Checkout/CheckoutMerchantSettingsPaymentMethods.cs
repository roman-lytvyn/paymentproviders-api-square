using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class CheckoutMerchantSettingsPaymentMethods
{
    /// <summary>Apple Pay.</summary>
    [JsonProperty("apple_pay")]
    public CheckoutMerchantSettingsPaymentMethodsPaymentMethod? ApplePay { get; set; }

    /// <summary>Google Pay.</summary>
    [JsonProperty("google_pay")]
    public CheckoutMerchantSettingsPaymentMethodsPaymentMethod? GooglePay { get; set; }

    /// <summary>Cash App Pay.</summary>
    [JsonProperty("cash_app")]
    public CheckoutMerchantSettingsPaymentMethodsPaymentMethod? CashApp { get; set; }

    /// <summary>Bank account (ACH). Enabled by default for eligible sellers who have not saved an ACH preference. A saved enabled or disabled choice takes precedence.</summary>
    [JsonProperty("bank_account")]
    public CheckoutMerchantSettingsPaymentMethodsPaymentMethod? BankAccount { get; set; }

    /// <summary>Afterpay/Clearpay.</summary>
    [JsonProperty("afterpay_clearpay")]
    public CheckoutMerchantSettingsPaymentMethodsAfterpayClearpay? AfterpayClearpay { get; set; }
}
