namespace PaymentProviders.Api.Square.Models;

/// <summary>The state of the order.</summary>
public static class OrderState
{
    public const string Open = "OPEN";

    public const string Completed = "COMPLETED";

    public const string Canceled = "CANCELED";

    public const string Draft = "DRAFT";
}
