using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class CheckoutLocationSettingsBranding
{
    /// <summary>Show the location logo on the checkout page. See HeaderType for possible values</summary>
    /// <seealso cref="CheckoutLocationSettingsBrandingHeaderType"/>
    [JsonProperty("header_type")]
    public string? HeaderType { get; set; }

    /// <summary>The HTML-supported hex color for the button on the checkout page (for example, "#FFFFFF").</summary>
    [JsonProperty("button_color")]
    public string? ButtonColor { get; set; }

    /// <summary>The shape of the button on the checkout page. See ButtonShape for possible values</summary>
    /// <seealso cref="CheckoutLocationSettingsBrandingButtonShape"/>
    [JsonProperty("button_shape")]
    public string? ButtonShape { get; set; }
}
