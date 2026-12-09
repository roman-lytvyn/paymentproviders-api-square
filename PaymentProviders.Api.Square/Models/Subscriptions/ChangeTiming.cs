namespace PaymentProviders.Api.Square.Models;

/// <summary>Supported timings when a pending change, as an action, takes place to a subscription.</summary>
public static class ChangeTiming
{
    public const string Immediate = "IMMEDIATE";

    public const string EndOfBillingCycle = "END_OF_BILLING_CYCLE";
}
