namespace PaymentProviders.Api.Square.Models;

/// <summary>Indicates the card transaction's current status.</summary>
public static class TenderCardDetailsStatus
{
    public const string Authorized = "AUTHORIZED";

    public const string Captured = "CAPTURED";

    public const string Voided = "VOIDED";

    public const string Failed = "FAILED";
}
