namespace PaymentProviders.Api.Square.Models;

/// <summary>List of possible destinations against which a payout can be made.</summary>
public static class DestinationType
{
    public const string BankAccount = "BANK_ACCOUNT";

    public const string Card = "CARD";

    public const string SquareBalance = "SQUARE_BALANCE";

    public const string SquareStoredBalance = "SQUARE_STORED_BALANCE";
}
