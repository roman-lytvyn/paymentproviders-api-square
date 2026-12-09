using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class UpdateMerchantSettingsRequest
{
    /// <summary>Describe your updates using the <c>merchant_settings</c> object. Make sure it contains only the fields that have changed.</summary>
    [JsonProperty("merchant_settings")]
    public CheckoutMerchantSettings? MerchantSettings { get; set; }
}
