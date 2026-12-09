using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents details about an <c>UNLINKED_ACTIVITY_REFUND</c> gift card activity type.</summary>
public class GiftCardActivityUnlinkedActivityRefund
{
    /// <summary>The amount added to the gift card for the refund. This value is a positive integer.</summary>
    [JsonProperty("amount_money")]
    public Money? AmountMoney { get; set; }

    /// <summary>A client-specified ID that associates the gift card activity with an entity in another system.</summary>
    [JsonProperty("reference_id")]
    public string? ReferenceId { get; set; }

    /// <summary>The ID of the refunded payment. This field is not used starting in Square version 2022-06-16.</summary>
    [JsonProperty("payment_id")]
    public string? PaymentId { get; set; }
}
