namespace PaymentProviders.Api.Square.Models;

/// <summary>Indicates the current verification status of a <c>BankAccount</c> object.</summary>
public static class BankAccountStatus
{
    public const string VerificationInProgress = "VERIFICATION_IN_PROGRESS";

    public const string Verified = "VERIFIED";

    public const string Disabled = "DISABLED";
}
