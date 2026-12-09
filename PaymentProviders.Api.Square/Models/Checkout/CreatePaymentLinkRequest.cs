using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class CreatePaymentLinkRequest
{
    /// <summary>A unique string that identifies this <c>CreatePaymentLinkRequest</c> request. If you do not provide a unique string (or provide an empty string as the value), the endpoint treats each request as independent. For more information, see Idempotency.</summary>
    [JsonProperty("idempotency_key")]
    public string? IdempotencyKey { get; set; }

    /// <summary>A description of the payment link. You provide this optional description that is useful in your application context. It is not used anywhere.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>Describes an ad hoc item and price for which to generate a quick pay checkout link. For more information, see Quick Pay Checkout.</summary>
    [JsonProperty("quick_pay")]
    public QuickPay? QuickPay { get; set; }

    /// <summary>Describes the <c>Order</c> for which to create a checkout link. For more information, see Square Order Checkout.</summary>
    [JsonProperty("order")]
    public Order? Order { get; set; }

    /// <summary>Describes optional fields to add to the resulting checkout page. For more information, see Optional Checkout Configurations.</summary>
    [JsonProperty("checkout_options")]
    public CheckoutOptions? CheckoutOptions { get; set; }

    /// <summary>Describes fields to prepopulate in the resulting checkout page. For more information, see Prepopulate the shipping address.</summary>
    [JsonProperty("pre_populated_data")]
    public PrePopulatedData? PrePopulatedData { get; set; }

    /// <summary>A note for the payment. After processing the payment, Square adds this note to the resulting <c>Payment</c> as well as the post payment confirmation email.</summary>
    [JsonProperty("payment_note")]
    public string? PaymentNote { get; set; }
}
