namespace PaymentProviders.Api.Square.Models;

/// <summary>The current state of a cash drawer shift.</summary>
public static class CashDrawerShiftState
{
    public const string Open = "OPEN";

    public const string Ended = "ENDED";

    public const string Closed = "CLOSED";
}
