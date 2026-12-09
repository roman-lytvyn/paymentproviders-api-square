using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Describes buyer data to prepopulate in the payment form. For more information, see Optional Checkout Configurations.</summary>
public class PrePopulatedData
{
    /// <summary>The buyer email to prepopulate in the payment form.</summary>
    [JsonProperty("buyer_email")]
    public string? BuyerEmail { get; set; }

    /// <summary>The buyer phone number to prepopulate in the payment form.</summary>
    [JsonProperty("buyer_phone_number")]
    public string? BuyerPhoneNumber { get; set; }

    /// <summary>The buyer address to prepopulate in the payment form.</summary>
    [JsonProperty("buyer_address")]
    public Address? BuyerAddress { get; set; }
}
