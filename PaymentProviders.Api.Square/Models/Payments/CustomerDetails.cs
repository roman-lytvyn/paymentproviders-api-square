using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Details about the customer making the payment.</summary>
public class CustomerDetails
{
    /// <summary>Indicates whether the customer initiated the payment.</summary>
    [JsonProperty("customer_initiated")]
    public bool? CustomerInitiated { get; set; }

    /// <summary>Indicates that the seller keyed in payment details on behalf of the customer. This is used to flag a payment as Mail Order / Telephone Order (MOTO).</summary>
    [JsonProperty("seller_keyed_in")]
    public bool? SellerKeyedIn { get; set; }
}
