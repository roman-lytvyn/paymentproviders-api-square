using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents additional data for rules with the <c>VISIT</c> accrual type.</summary>
public class LoyaltyProgramAccrualRuleVisitData
{
    /// <summary>The minimum purchase required during the visit to quality for points.</summary>
    [JsonProperty("minimum_amount_money")]
    public Money? MinimumAmountMoney { get; set; }

    /// <summary>Indicates how taxes should be treated when calculating the purchase amount to determine whether the visit qualifies for points. This setting applies only if <c>minimum_amount_money</c> is specified. See LoyaltyProgramAccrualRuleTaxMode for possible values</summary>
    /// <seealso cref="LoyaltyProgramAccrualRuleTaxMode"/>
    [JsonProperty("tax_mode")]
    public string? TaxMode { get; set; }
}
