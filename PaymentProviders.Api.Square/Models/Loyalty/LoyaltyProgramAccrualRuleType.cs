namespace PaymentProviders.Api.Square.Models;

/// <summary>The type of the accrual rule that defines how buyers can earn points.</summary>
public static class LoyaltyProgramAccrualRuleType
{
    public const string Visit = "VISIT";

    public const string Spend = "SPEND";

    public const string ItemVariation = "ITEM_VARIATION";

    public const string Category = "CATEGORY";
}
