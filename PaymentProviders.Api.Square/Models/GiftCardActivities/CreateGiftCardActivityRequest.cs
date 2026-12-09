using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>A request to create a gift card activity.</summary>
public class CreateGiftCardActivityRequest
{
    /// <summary>A unique string that identifies the <c>CreateGiftCardActivity</c> request.</summary>
    [JsonProperty("idempotency_key")]
    public string? IdempotencyKey { get; set; }

    /// <summary>The activity to create for the gift card. This activity must specify <c>gift_card_id</c> or <c>gift_card_gan</c> for the target gift card, the <c>location_id</c> where the activity occurred, and the activity <c>type</c> along with the corresponding activity details.</summary>
    [JsonProperty("gift_card_activity")]
    public GiftCardActivity? GiftCardActivity { get; set; }
}
