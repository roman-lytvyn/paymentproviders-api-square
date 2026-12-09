using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class UpdateLocationSettingsRequest
{
    /// <summary>Describe your updates using the <c>location_settings</c> object. Make sure it contains only the fields that have changed.</summary>
    [JsonProperty("location_settings")]
    public CheckoutLocationSettings? LocationSettings { get; set; }
}
