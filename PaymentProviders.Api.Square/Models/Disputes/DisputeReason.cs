namespace PaymentProviders.Api.Square.Models;

/// <summary>The list of possible reasons why a cardholder might initiate a dispute with their bank.</summary>
public static class DisputeReason
{
    public const string AmountDiffers = "AMOUNT_DIFFERS";

    public const string Cancelled = "CANCELLED";

    public const string Duplicate = "DUPLICATE";

    public const string NoKnowledge = "NO_KNOWLEDGE";

    public const string NotAsDescribed = "NOT_AS_DESCRIBED";

    public const string NotReceived = "NOT_RECEIVED";

    public const string PaidByOtherMeans = "PAID_BY_OTHER_MEANS";

    public const string CustomerRequestsCredit = "CUSTOMER_REQUESTS_CREDIT";

    public const string EmvLiabilityShift = "EMV_LIABILITY_SHIFT";
}
