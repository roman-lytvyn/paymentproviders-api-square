namespace PaymentProviders.Api.Square.Models;

public static class ActionCancelReason
{
    public const string BuyerCanceled = "BUYER_CANCELED";

    public const string SellerCanceled = "SELLER_CANCELED";

    public const string TimedOut = "TIMED_OUT";
}
