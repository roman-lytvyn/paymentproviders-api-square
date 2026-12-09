using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class CheckoutLocationSettingsCoupons
{
    /// <summary>Indicates whether coupons are enabled for this location.</summary>
    [JsonProperty("enabled")]
    public bool? Enabled { get; set; }
}
