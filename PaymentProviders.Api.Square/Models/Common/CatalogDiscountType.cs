namespace PaymentProviders.Api.Square.Models;

/// <summary>How to apply a CatalogDiscount to a CatalogItem.</summary>
public static class CatalogDiscountType
{
    public const string FixedPercentage = "FIXED_PERCENTAGE";

    public const string FixedAmount = "FIXED_AMOUNT";

    public const string VariablePercentage = "VARIABLE_PERCENTAGE";

    public const string VariableAmount = "VARIABLE_AMOUNT";
}
