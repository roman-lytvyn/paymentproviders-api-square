using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents an action performed on a gift card that affects its state or balance. A gift card activity contains information about a specific activity type. For example, a <c>REDEEM</c> activity includes a <c>redeem_activity_details</c> field that contains information about the redemption.</summary>
public class GiftCardActivity
{
    /// <summary>The Square-assigned ID of the gift card activity.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The type of gift card activity. See Type for possible values</summary>
    /// <seealso cref="GiftCardActivityType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>The ID of the business location where the activity occurred.</summary>
    [JsonProperty("location_id")]
    public string? LocationId { get; set; }

    /// <summary>The timestamp when the gift card activity was created, in RFC 3339 format.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>The gift card ID. When creating a gift card activity, <c>gift_card_id</c> is not required if <c>gift_card_gan</c> is specified.</summary>
    [JsonProperty("gift_card_id")]
    public string? GiftCardId { get; set; }

    /// <summary>The gift card account number (GAN). When creating a gift card activity, <c>gift_card_gan</c> is not required if <c>gift_card_id</c> is specified.</summary>
    [JsonProperty("gift_card_gan")]
    public string? GiftCardGan { get; set; }

    /// <summary>The final balance on the gift card after the action is completed.</summary>
    [JsonProperty("gift_card_balance_money")]
    public Money? GiftCardBalanceMoney { get; set; }

    /// <summary>Additional details about a <c>LOAD</c> activity, which is used to reload money onto a gift card.</summary>
    [JsonProperty("load_activity_details")]
    public GiftCardActivityLoad? LoadActivityDetails { get; set; }

    /// <summary>Additional details about an <c>ACTIVATE</c> activity, which is used to activate a gift card with an initial balance.</summary>
    [JsonProperty("activate_activity_details")]
    public GiftCardActivityActivate? ActivateActivityDetails { get; set; }

    /// <summary>Additional details about a <c>REDEEM</c> activity, which is used to redeem a gift card for a purchase. For applications that process payments using the Square Payments API, Square creates a <c>REDEEM</c> activity that updates the gift card balance after the corresponding CreatePayment request is completed. Applications that use a custom payment processing system must call CreateGiftCardActivity to create the <c>REDEEM</c> activity.</summary>
    [JsonProperty("redeem_activity_details")]
    public GiftCardActivityRedeem? RedeemActivityDetails { get; set; }

    /// <summary>Additional details about a <c>CLEAR_BALANCE</c> activity, which is used to set the balance of a gift card to zero.</summary>
    [JsonProperty("clear_balance_activity_details")]
    public GiftCardActivityClearBalance? ClearBalanceActivityDetails { get; set; }

    /// <summary>Additional details about a <c>DEACTIVATE</c> activity, which is used to deactivate a gift card.</summary>
    [JsonProperty("deactivate_activity_details")]
    public GiftCardActivityDeactivate? DeactivateActivityDetails { get; set; }

    /// <summary>Additional details about an <c>ADJUST_INCREMENT</c> activity, which is used to add money to a gift card outside of a typical <c>ACTIVATE</c>, <c>LOAD</c>, or <c>REFUND</c> activity flow.</summary>
    [JsonProperty("adjust_increment_activity_details")]
    public GiftCardActivityAdjustIncrement? AdjustIncrementActivityDetails { get; set; }

    /// <summary>Additional details about an <c>ADJUST_DECREMENT</c> activity, which is used to deduct money from a gift card outside of a typical <c>REDEEM</c> activity flow.</summary>
    [JsonProperty("adjust_decrement_activity_details")]
    public GiftCardActivityAdjustDecrement? AdjustDecrementActivityDetails { get; set; }

    /// <summary>Additional details about a <c>REFUND</c> activity, which is used to add money to a gift card when refunding a payment. For applications that refund payments to a gift card using the Square Refunds API, Square automatically creates a <c>REFUND</c> activity that updates the gift card balance after a RefundPayment request is completed. Applications that use a custom processing system must call CreateGiftCardActivity to create the <c>REFUND</c> activity.</summary>
    [JsonProperty("refund_activity_details")]
    public GiftCardActivityRefund? RefundActivityDetails { get; set; }

    /// <summary>Additional details about an <c>UNLINKED_ACTIVITY_REFUND</c> activity. This activity is used to add money to a gift card when refunding a payment that was processed using a custom payment processing system and not linked to the gift card.</summary>
    [JsonProperty("unlinked_activity_refund_activity_details")]
    public GiftCardActivityUnlinkedActivityRefund? UnlinkedActivityRefundActivityDetails { get; set; }

    /// <summary>Additional details about an <c>IMPORT</c> activity, which Square uses to import a third-party gift card with a balance.</summary>
    [JsonProperty("import_activity_details")]
    public GiftCardActivityImport? ImportActivityDetails { get; set; }

    /// <summary>Additional details about a <c>BLOCK</c> activity, which Square uses to temporarily block a gift card.</summary>
    [JsonProperty("block_activity_details")]
    public GiftCardActivityBlock? BlockActivityDetails { get; set; }

    /// <summary>Additional details about an <c>UNBLOCK</c> activity, which Square uses to unblock a gift card.</summary>
    [JsonProperty("unblock_activity_details")]
    public GiftCardActivityUnblock? UnblockActivityDetails { get; set; }

    /// <summary>Additional details about an <c>IMPORT_REVERSAL</c> activity, which Square uses to reverse the import of a third-party gift card.</summary>
    [JsonProperty("import_reversal_activity_details")]
    public GiftCardActivityImportReversal? ImportReversalActivityDetails { get; set; }

    /// <summary>Additional details about a <c>TRANSFER_BALANCE_TO</c> activity, which Square uses to add money to a gift card as the result of a transfer from another gift card.</summary>
    [JsonProperty("transfer_balance_to_activity_details")]
    public GiftCardActivityTransferBalanceTo? TransferBalanceToActivityDetails { get; set; }

    /// <summary>Additional details about a <c>TRANSFER_BALANCE_FROM</c> activity, which Square uses to deduct money from a gift as the result of a transfer to another gift card.</summary>
    [JsonProperty("transfer_balance_from_activity_details")]
    public GiftCardActivityTransferBalanceFrom? TransferBalanceFromActivityDetails { get; set; }
}
