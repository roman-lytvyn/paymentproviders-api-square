namespace PaymentProviders.Api.Square.Models;

/// <summary>Indicates how the discount is applied to the associated line item or order.</summary>
public static class OrderLineItemDiscountType
{
    public const string UnknownDiscount = "UNKNOWN_DISCOUNT";

    public const string FixedPercentage = "FIXED_PERCENTAGE";

    public const string FixedAmount = "FIXED_AMOUNT";

    public const string VariablePercentage = "VARIABLE_PERCENTAGE";

    public const string VariableAmount = "VARIABLE_AMOUNT";
}
