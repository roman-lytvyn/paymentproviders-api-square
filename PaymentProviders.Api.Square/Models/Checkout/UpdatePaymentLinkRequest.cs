using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class UpdatePaymentLinkRequest
{
    /// <summary>The <c>payment_link</c> object describing the updates to apply. For more information, see Update a payment link.</summary>
    [JsonProperty("payment_link")]
    public PaymentLink? PaymentLink { get; set; }
}
