using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>The settings allowed for AfterpayClearpay.</summary>
public class CheckoutMerchantSettingsPaymentMethodsAfterpayClearpay
{
    /// <summary>Afterpay is shown as an option for order totals falling within the configured range.</summary>
    [JsonProperty("order_eligibility_range")]
    public CheckoutMerchantSettingsPaymentMethodsAfterpayClearpayEligibilityRange? OrderEligibilityRange { get; set; }

    /// <summary>Afterpay is shown as an option for item totals falling within the configured range.</summary>
    [JsonProperty("item_eligibility_range")]
    public CheckoutMerchantSettingsPaymentMethodsAfterpayClearpayEligibilityRange? ItemEligibilityRange { get; set; }

    /// <summary>Indicates whether the payment method is enabled for the account.</summary>
    [JsonProperty("enabled")]
    public bool? Enabled { get; set; }
}
