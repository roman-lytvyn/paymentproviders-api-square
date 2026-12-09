namespace PaymentProviders.Api.Square.Models;

/// <summary>The capabilities a location might have.</summary>
public static class LocationCapability
{
    public const string CreditCardProcessing = "CREDIT_CARD_PROCESSING";

    public const string AutomaticTransfers = "AUTOMATIC_TRANSFERS";

    public const string UnlinkedRefunds = "UNLINKED_REFUNDS";
}
