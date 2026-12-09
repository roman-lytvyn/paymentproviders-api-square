using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class CheckoutLocationSettingsTipping
{
    /// <summary>Set three custom percentage amounts that buyers can select at checkout. If Smart Tip is enabled, this only applies to transactions totaling $10 or more.</summary>
    [JsonProperty("percentages")]
    public List<long>? Percentages { get; set; }

    /// <summary>Enables Smart Tip Amounts. If Smart Tip Amounts is enabled, tipping works as follows: If a transaction is less than $10, the available tipping options include No Tip, $1, $2, or $3. If a transaction is $10 or more, the available tipping options include No Tip, 15%, 20%, or 25%. You can set custom percentage amounts with the <c>percentages</c> field.</summary>
    [JsonProperty("smart_tipping_enabled")]
    public bool? SmartTippingEnabled { get; set; }

    /// <summary>Set the pre-selected percentage amounts that appear at checkout. If Smart Tip is enabled, this only applies to transactions totaling $10 or more.</summary>
    [JsonProperty("default_percent")]
    public long? DefaultPercent { get; set; }

    /// <summary>Show the Smart Tip Amounts for this location.</summary>
    [JsonProperty("smart_tips")]
    public List<Money>? SmartTips { get; set; }

    /// <summary>Set the pre-selected whole amount that appears at checkout when Smart Tip is enabled and the transaction amount is less than $10.</summary>
    [JsonProperty("default_smart_tip")]
    public Money? DefaultSmartTip { get; set; }
}
