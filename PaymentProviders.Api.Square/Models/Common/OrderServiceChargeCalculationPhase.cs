namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a phase in the process of calculating order totals. Service charges are applied after the indicated phase. Read more about how order totals are calculated.</summary>
public static class OrderServiceChargeCalculationPhase
{
    public const string SubtotalPhase = "SUBTOTAL_PHASE";

    public const string TotalPhase = "TOTAL_PHASE";

    public const string ApportionedPercentagePhase = "APPORTIONED_PERCENTAGE_PHASE";

    public const string ApportionedAmountPhase = "APPORTIONED_AMOUNT_PHASE";
}
