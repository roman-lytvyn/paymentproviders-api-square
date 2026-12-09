using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a CreateGiftCard request.</summary>
public class CreateGiftCardRequest
{
    /// <summary>A unique identifier for this request, used to ensure idempotency. For more information, see Idempotency.</summary>
    [JsonProperty("idempotency_key")]
    public string? IdempotencyKey { get; set; }

    /// <summary>The ID of the location where the gift card should be registered for reporting purposes. Gift cards can be redeemed at any of the seller's locations.</summary>
    [JsonProperty("location_id")]
    public string? LocationId { get; set; }

    /// <summary>The gift card to create. The <c>type</c> field is required for this request. The <c>gan_source</c> and <c>gan</c> fields are included as follows: To direct Square to generate a 16-digit GAN, omit <c>gan_source</c> and <c>gan</c>. To provide a custom GAN, include <c>gan_source</c> and <c>gan</c>. - For <c>gan_source</c>, specify <c>OTHER</c>. - For <c>gan</c>, provide a custom GAN containing 8 to 20 alphanumeric characters. The GAN must be unique for the seller and cannot start with the same bank identification number (BIN) as major credit cards. Do not use GANs that are easy to guess (such as 12345678) because they greatly increase the risk of fraud. It is the responsibility of the developer to ensure the security of their custom GANs. For more information, see Custom GANs. To register an unused, physical gift card that the seller previously ordered from Square, include <c>gan</c> and provide the GAN that is printed on the gift card.</summary>
    [JsonProperty("gift_card")]
    public GiftCard? GiftCard { get; set; }
}
