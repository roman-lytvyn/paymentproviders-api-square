namespace PaymentProviders.Api.Square.Models;

/// <summary>Indicates the status of a gift card redemption. This status is relevant only for redemptions made from Square products (such as Square Point of Sale) because Square products use a two-state process. Gift cards redeemed using the Gift Card Activities API always have a <c>COMPLETED</c> status.</summary>
public static class GiftCardActivityRedeemStatus
{
    public const string Pending = "PENDING";

    public const string Completed = "COMPLETED";

    public const string Canceled = "CANCELED";
}
