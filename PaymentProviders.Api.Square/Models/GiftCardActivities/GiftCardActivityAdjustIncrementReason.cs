namespace PaymentProviders.Api.Square.Models;

/// <summary>Indicates the reason for adding money to a gift card.</summary>
public static class GiftCardActivityAdjustIncrementReason
{
    public const string Complimentary = "COMPLIMENTARY";

    public const string SupportIssue = "SUPPORT_ISSUE";

    public const string TransactionVoided = "TRANSACTION_VOIDED";
}
