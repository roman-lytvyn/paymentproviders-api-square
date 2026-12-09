using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents details about a <c>TRANSFER_BALANCE_FROM</c> gift card activity type.</summary>
public class GiftCardActivityTransferBalanceFrom
{
    /// <summary>The ID of the gift card to which the specified amount was transferred.</summary>
    [JsonProperty("transfer_to_gift_card_id")]
    public string? TransferToGiftCardId { get; set; }

    /// <summary>The amount deducted from the gift card for the transfer. This value is a positive integer.</summary>
    [JsonProperty("amount_money")]
    public Money? AmountMoney { get; set; }
}
