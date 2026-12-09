namespace PaymentProviders.Api.Square.Models;

/// <summary>Indicates the automatic payment method for an invoice payment request.</summary>
public static class InvoiceAutomaticPaymentSource
{
    public const string None = "NONE";

    public const string CardOnFile = "CARD_ON_FILE";

    public const string BankOnFile = "BANK_ON_FILE";
}
