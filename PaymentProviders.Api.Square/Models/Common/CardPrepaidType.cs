namespace PaymentProviders.Api.Square.Models;

/// <summary>Indicates a card's prepaid type, such as <c>NOT_PREPAID</c> or <c>PREPAID</c>.</summary>
public static class CardPrepaidType
{
    public const string UnknownPrepaidType = "UNKNOWN_PREPAID_TYPE";

    public const string NotPrepaid = "NOT_PREPAID";

    public const string Prepaid = "PREPAID";
}
