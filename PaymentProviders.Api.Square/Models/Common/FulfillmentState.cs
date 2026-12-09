namespace PaymentProviders.Api.Square.Models;

/// <summary>The current state of this fulfillment.</summary>
public static class FulfillmentState
{
    public const string Proposed = "PROPOSED";

    public const string Reserved = "RESERVED";

    public const string Prepared = "PREPARED";

    public const string Completed = "COMPLETED";

    public const string Canceled = "CANCELED";

    public const string Failed = "FAILED";
}
