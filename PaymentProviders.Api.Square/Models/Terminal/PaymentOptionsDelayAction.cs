namespace PaymentProviders.Api.Square.Models;

/// <summary>Describes the action to be applied to a delayed capture payment when the delay_duration has elapsed.</summary>
public static class PaymentOptionsDelayAction
{
    public const string Cancel = "CANCEL";

    public const string Complete = "COMPLETE";
}
