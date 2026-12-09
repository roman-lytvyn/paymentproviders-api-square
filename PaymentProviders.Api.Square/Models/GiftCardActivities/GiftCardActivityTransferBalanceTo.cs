using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents details about a <c>TRANSFER_BALANCE_TO</c> gift card activity type.</summary>
public class GiftCardActivityTransferBalanceTo
{
    /// <summary>The ID of the gift card from which the specified amount was transferred.</summary>
    [JsonProperty("transfer_from_gift_card_id")]
    public string? TransferFromGiftCardId { get; set; }

    /// <summary>The amount added to the gift card balance for the transfer. This value is a positive integer.</summary>
    [JsonProperty("amount_money")]
    public Money? AmountMoney { get; set; }
}
