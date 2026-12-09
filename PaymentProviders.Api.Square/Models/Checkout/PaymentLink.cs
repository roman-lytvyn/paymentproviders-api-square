using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class PaymentLink
{
    /// <summary>The Square-assigned ID of the payment link.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The Square-assigned version number, which is incremented each time an update is committed to the payment link.</summary>
    [JsonProperty("version")]
    public long? Version { get; set; }

    /// <summary>The optional description of the <c>payment_link</c> object. It is primarily for use by your application and is not used anywhere.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>The ID of the order associated with the payment link.</summary>
    [JsonProperty("order_id")]
    public string? OrderId { get; set; }

    /// <summary>The checkout options configured for the payment link. For more information, see Optional Checkout Configurations.</summary>
    [JsonProperty("checkout_options")]
    public CheckoutOptions? CheckoutOptions { get; set; }

    /// <summary>Describes buyer data to prepopulate on the checkout page.</summary>
    [JsonProperty("pre_populated_data")]
    public PrePopulatedData? PrePopulatedData { get; set; }

    /// <summary>The shortened URL of the payment link.</summary>
    [JsonProperty("url")]
    public string? Url { get; set; }

    /// <summary>The long URL of the payment link.</summary>
    [JsonProperty("long_url")]
    public string? LongUrl { get; set; }

    /// <summary>The timestamp when the payment link was created, in RFC 3339 format.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>The timestamp when the payment link was last updated, in RFC 3339 format.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }

    /// <summary>A note for the payment. After processing the payment, Square adds this note to the resulting <c>Payment</c> as well as the post payment confirmation email.</summary>
    [JsonProperty("payment_note")]
    public string? PaymentNote { get; set; }
}
