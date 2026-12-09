namespace PaymentProviders.Api.Square.Models;

/// <summary>Indicates how taxes should be treated when calculating the purchase amount used for loyalty points accrual. This setting applies only to <c>SPEND</c> accrual rules or <c>VISIT</c> accrual rules that have a minimum spend requirement.</summary>
public static class LoyaltyProgramAccrualRuleTaxMode
{
    public const string BeforeTax = "BEFORE_TAX";

    public const string AfterTax = "AFTER_TAX";
}
