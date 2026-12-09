using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class CheckoutLocationSettings
{
    /// <summary>The ID of the location that these settings apply to.</summary>
    [JsonProperty("location_id")]
    public string? LocationId { get; set; }

    /// <summary>Indicates whether customers are allowed to leave notes at checkout.</summary>
    [JsonProperty("customer_notes_enabled")]
    public bool? CustomerNotesEnabled { get; set; }

    /// <summary>Policy information is displayed at the bottom of the checkout pages. You can set a maximum of two policies.</summary>
    [JsonProperty("policies")]
    public List<CheckoutLocationSettingsPolicy>? Policies { get; set; }

    /// <summary>The branding settings for this location.</summary>
    [JsonProperty("branding")]
    public CheckoutLocationSettingsBranding? Branding { get; set; }

    /// <summary>The tip settings for this location.</summary>
    [JsonProperty("tipping")]
    public CheckoutLocationSettingsTipping? Tipping { get; set; }

    /// <summary>The coupon settings for this location.</summary>
    [JsonProperty("coupons")]
    public CheckoutLocationSettingsCoupons? Coupons { get; set; }

    /// <summary>The timestamp when the settings were last updated, in RFC 3339 format. Examples for January 25th, 2020 6:25:34pm Pacific Standard Time: UTC: 2020-01-26T02:25:34Z Pacific Standard Time with UTC offset: 2020-01-25T18:25:34-08:00</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }
}
