namespace PaymentProviders.Api.Square.Models;

/// <summary>Indicates the financial purpose of the bank account.</summary>
public static class BankAccountType
{
    public const string Checking = "CHECKING";

    public const string Savings = "SAVINGS";

    public const string Investment = "INVESTMENT";

    public const string Other = "OTHER";

    public const string BusinessChecking = "BUSINESS_CHECKING";
}
