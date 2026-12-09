namespace PaymentProviders.Api.Square.Models;

/// <summary>Supported info codes of a subscription event.</summary>
public static class SubscriptionEventInfoCode
{
    public const string LocationNotActive = "LOCATION_NOT_ACTIVE";

    public const string LocationCannotAcceptPayment = "LOCATION_CANNOT_ACCEPT_PAYMENT";

    public const string CustomerDeleted = "CUSTOMER_DELETED";

    public const string CustomerNoEmail = "CUSTOMER_NO_EMAIL";

    public const string CustomerNoName = "CUSTOMER_NO_NAME";

    public const string UserProvided = "USER_PROVIDED";
}
