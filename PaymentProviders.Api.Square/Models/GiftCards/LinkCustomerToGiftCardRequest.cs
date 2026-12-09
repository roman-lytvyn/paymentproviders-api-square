using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>A request to link a customer to a gift card.</summary>
public class LinkCustomerToGiftCardRequest
{
    /// <summary>The ID of the customer to link to the gift card.</summary>
    [JsonProperty("customer_id")]
    public string? CustomerId { get; set; }
}
