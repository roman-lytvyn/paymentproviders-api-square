using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>The settings allowed for a payment method.</summary>
public class CheckoutMerchantSettingsPaymentMethodsPaymentMethod
{
    /// <summary>Indicates whether the payment method is enabled for the account.</summary>
    [JsonProperty("enabled")]
    public bool? Enabled { get; set; }
}
