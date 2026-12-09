namespace PaymentProviders.Api.Square.Models;

/// <summary>Supported booking statuses.</summary>
public static class BookingStatus
{
    public const string Pending = "PENDING";

    public const string CancelledByCustomer = "CANCELLED_BY_CUSTOMER";

    public const string CancelledBySeller = "CANCELLED_BY_SELLER";

    public const string Declined = "DECLINED";

    public const string Accepted = "ACCEPTED";

    public const string NoShow = "NO_SHOW";
}
