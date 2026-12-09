namespace PaymentProviders.Api.Square.Models;

/// <summary>Indicates a card's type, such as <c>CREDIT</c> or <c>DEBIT</c>.</summary>
public static class CardType
{
    public const string UnknownCardType = "UNKNOWN_CARD_TYPE";

    public const string Credit = "CREDIT";

    public const string Debit = "DEBIT";
}
