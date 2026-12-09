using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents details about a <c>REFUND</c> gift card activity type.</summary>
public class GiftCardActivityRefund
{
    /// <summary>The ID of the refunded <c>REDEEM</c> gift card activity. Square populates this field if the <c>payment_id</c> in the corresponding RefundPayment request represents a gift card redemption. For applications that use a custom payment processing system, this field is required when creating a <c>REFUND</c> activity. The provided <c>REDEEM</c> activity ID must be linked to the same gift card.</summary>
    [JsonProperty("redeem_activity_id")]
    public string? RedeemActivityId { get; set; }

    /// <summary>The amount added to the gift card for the refund. This value is a positive integer. This field is required when creating a <c>REFUND</c> activity. The amount can represent a full or partial refund.</summary>
    [JsonProperty("amount_money")]
    public Money? AmountMoney { get; set; }

    /// <summary>A client-specified ID that associates the gift card activity with an entity in another system.</summary>
    [JsonProperty("reference_id")]
    public string? ReferenceId { get; set; }

    /// <summary>The ID of the refunded payment. Square populates this field if the refund is for a payment processed by Square. This field matches the <c>payment_id</c> in the corresponding RefundPayment request.</summary>
    [JsonProperty("payment_id")]
    public string? PaymentId { get; set; }
}
