namespace PaymentProviders.Api.Square.Models;

/// <summary>Indicates the type of the payment request. For more information, see Configuring payment requests.</summary>
public static class InvoiceRequestType
{
    public const string Balance = "BALANCE";

    public const string Deposit = "DEPOSIT";

    public const string Installment = "INSTALLMENT";
}
