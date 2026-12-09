using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a Square gift card.</summary>
public class GiftCard
{
    /// <summary>The Square-assigned ID of the gift card.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The gift card type. See Type for possible values</summary>
    /// <seealso cref="GiftCardType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>The source that generated the gift card account number (GAN). The default value is <c>SQUARE</c>. See GANSource for possible values</summary>
    /// <seealso cref="GiftCardGANSource"/>
    [JsonProperty("gan_source")]
    public string? GanSource { get; set; }

    /// <summary>The current gift card state. See Status for possible values</summary>
    /// <seealso cref="GiftCardStatus"/>
    [JsonProperty("state")]
    public string? State { get; set; }

    /// <summary>The current gift card balance. This balance is always greater than or equal to zero.</summary>
    [JsonProperty("balance_money")]
    public Money? BalanceMoney { get; set; }

    /// <summary>The gift card account number (GAN). Buyers can use the GAN to make purchases or check the gift card balance.</summary>
    [JsonProperty("gan")]
    public string? Gan { get; set; }

    /// <summary>The timestamp when the gift card was created, in RFC 3339 format. In the case of a digital gift card, it is the time when you create a card (using the Square Point of Sale application, Seller Dashboard, or Gift Cards API). In the case of a plastic gift card, it is the time when Square associates the card with the seller at the time of activation.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>The IDs of the customer profiles to whom this gift card is linked.</summary>
    [JsonProperty("customer_ids")]
    public List<string>? CustomerIds { get; set; }
}
