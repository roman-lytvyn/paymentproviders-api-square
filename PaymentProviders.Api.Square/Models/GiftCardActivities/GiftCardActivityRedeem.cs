using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents details about a <c>REDEEM</c> gift card activity type.</summary>
public class GiftCardActivityRedeem
{
    /// <summary>The amount deducted from the gift card for the redemption. This value is a positive integer. Applications that use a custom payment processing system must specify this amount in the CreateGiftCardActivity request.</summary>
    [JsonProperty("amount_money")]
    public Money? AmountMoney { get; set; }

    /// <summary>The ID of the payment that represents the gift card redemption. Square populates this field if the payment was processed by Square.</summary>
    [JsonProperty("payment_id")]
    public string? PaymentId { get; set; }

    /// <summary>A client-specified ID that associates the gift card activity with an entity in another system. Applications that use a custom payment processing system can use this field to track information related to an order or payment.</summary>
    [JsonProperty("reference_id")]
    public string? ReferenceId { get; set; }

    /// <summary>The status of the gift card redemption. Gift cards redeemed from Square Point of Sale or the Square Seller Dashboard use a two-state process: <c>PENDING</c> to <c>COMPLETED</c> or <c>PENDING</c> to <c>CANCELED</c>. Gift cards redeemed using the Gift Card Activities API always have a <c>COMPLETED</c> status. See Status for possible values</summary>
    /// <seealso cref="GiftCardActivityRedeemStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }
}
