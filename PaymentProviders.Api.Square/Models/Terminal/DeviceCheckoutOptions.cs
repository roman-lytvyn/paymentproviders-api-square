using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class DeviceCheckoutOptions
{
    /// <summary>The unique ID of the device intended for this <c>TerminalCheckout</c>. A list of <c>DeviceCode</c> objects can be retrieved from the /v2/devices/codes endpoint. Match a <c>DeviceCode.device_id</c> value with <c>device_id</c> to get the associated device code.</summary>
    [JsonProperty("device_id")]
    public string? DeviceId { get; set; }

    /// <summary>Instructs the device to skip the receipt screen. Defaults to false.</summary>
    [JsonProperty("skip_receipt_screen")]
    public bool? SkipReceiptScreen { get; set; }

    /// <summary>Indicates that signature collection is desired during checkout. Defaults to false.</summary>
    [JsonProperty("collect_signature")]
    public bool? CollectSignature { get; set; }

    /// <summary>Tip-specific settings.</summary>
    [JsonProperty("tip_settings")]
    public TipSettings? TipSettings { get; set; }

    /// <summary>Show the itemization screen prior to taking a payment. This field is only meaningful when the checkout includes an order ID. Defaults to true.</summary>
    [JsonProperty("show_itemized_cart")]
    public bool? ShowItemizedCart { get; set; }

    /// <summary>Controls whether the mobile client applies Auto Card Surcharge (ACS) during checkout. If true, ACS is applied based on Dashboard configuration. If false, ACS is not applied regardless of that configuration. For more information, see Add a Card Surcharge.</summary>
    [JsonProperty("allow_auto_card_surcharge")]
    public bool? AllowAutoCardSurcharge { get; set; }
}
