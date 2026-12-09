using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>A range of purchase price that qualifies.</summary>
public class CheckoutMerchantSettingsPaymentMethodsAfterpayClearpayEligibilityRange
{
    /// <summary>The lower bound of the range.</summary>
    [JsonProperty("min")]
    public Money? Min { get; set; }

    /// <summary>The upper bound of the range.</summary>
    [JsonProperty("max")]
    public Money? Max { get; set; }
}
