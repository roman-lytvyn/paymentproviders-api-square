namespace PaymentProviders.Api.Square.Models;

/// <summary>When to calculate the taxes due on a cart.</summary>
public static class TaxCalculationPhase
{
    public const string TaxSubtotalPhase = "TAX_SUBTOTAL_PHASE";

    public const string TaxTotalPhase = "TAX_TOTAL_PHASE";
}
