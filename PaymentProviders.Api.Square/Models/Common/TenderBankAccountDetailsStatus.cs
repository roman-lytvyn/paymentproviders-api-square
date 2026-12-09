namespace PaymentProviders.Api.Square.Models;

/// <summary>Indicates the bank account payment's current status.</summary>
public static class TenderBankAccountDetailsStatus
{
    public const string Pending = "PENDING";

    public const string Completed = "COMPLETED";

    public const string Failed = "FAILED";
}
