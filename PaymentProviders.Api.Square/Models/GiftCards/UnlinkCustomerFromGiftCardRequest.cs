using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>A request to unlink a customer from a gift card.</summary>
public class UnlinkCustomerFromGiftCardRequest
{
    /// <summary>The ID of the customer to unlink from the gift card.</summary>
    [JsonProperty("customer_id")]
    public string? CustomerId { get; set; }
}
