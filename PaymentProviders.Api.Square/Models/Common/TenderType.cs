namespace PaymentProviders.Api.Square.Models;

/// <summary>Indicates a tender's type.</summary>
public static class TenderType
{
    public const string Card = "CARD";

    public const string Cash = "CASH";

    public const string ThirdPartyCard = "THIRD_PARTY_CARD";

    public const string SquareGiftCard = "SQUARE_GIFT_CARD";

    public const string NoSale = "NO_SALE";

    public const string BankAccount = "BANK_ACCOUNT";

    public const string Wallet = "WALLET";

    public const string BuyNowPayLater = "BUY_NOW_PAY_LATER";

    public const string SquareAccount = "SQUARE_ACCOUNT";

    public const string Other = "OTHER";
}
