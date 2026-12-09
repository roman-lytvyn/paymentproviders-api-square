using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Describes a phase in a subscription plan variation. For more information, see Subscription Plans and Variations.</summary>
public class SubscriptionPhase
{
    /// <summary>The Square-assigned ID of the subscription phase. This field cannot be changed after a <c>SubscriptionPhase</c> is created.</summary>
    [JsonProperty("uid")]
    public string? Uid { get; set; }

    /// <summary>The billing cadence of the phase. For example, weekly or monthly. This field cannot be changed after a <c>SubscriptionPhase</c> is created. See SubscriptionCadence for possible values</summary>
    /// <seealso cref="SubscriptionCadence"/>
    [JsonProperty("cadence")]
    public string? Cadence { get; set; }

    /// <summary>The number of <c>cadence</c>s the phase lasts. If not set, the phase never ends. Only the last phase can be indefinite. This field cannot be changed after a <c>SubscriptionPhase</c> is created.</summary>
    [JsonProperty("periods")]
    public long? Periods { get; set; }

    /// <summary>The amount to bill for each <c>cadence</c>. Failure to specify this field results in a <c>MISSING_REQUIRED_PARAMETER</c> error at runtime.</summary>
    [JsonProperty("recurring_price_money")]
    public Money? RecurringPriceMoney { get; set; }

    /// <summary>The position this phase appears in the sequence of phases defined for the plan, indexed from 0. This field cannot be changed after a <c>SubscriptionPhase</c> is created.</summary>
    [JsonProperty("ordinal")]
    public long? Ordinal { get; set; }

    /// <summary>The subscription pricing.</summary>
    [JsonProperty("pricing")]
    public SubscriptionPricing? Pricing { get; set; }
}
