using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Information about the fulfillment recipient.</summary>
public class FulfillmentRecipient
{
    /// <summary>The ID of the customer associated with the fulfillment. If <c>customer_id</c> is provided, the fulfillment recipient's <c>display_name</c>, <c>email_address</c>, and <c>phone_number</c> are automatically populated from the targeted customer profile. If these fields are set in the request, the request values override the information from the customer profile. If the targeted customer profile does not contain the necessary information and these fields are left unset, the request results in an error.</summary>
    [JsonProperty("customer_id")]
    public string? CustomerId { get; set; }

    /// <summary>The display name of the fulfillment recipient. This field is required. If provided, the display name overrides the corresponding customer profile value indicated by <c>customer_id</c>.</summary>
    [JsonProperty("display_name")]
    public string? DisplayName { get; set; }

    /// <summary>The email address of the fulfillment recipient. If provided, the email address overrides the corresponding customer profile value indicated by <c>customer_id</c>.</summary>
    [JsonProperty("email_address")]
    public string? EmailAddress { get; set; }

    /// <summary>The phone number of the fulfillment recipient. This field is required. If provided, the phone number overrides the corresponding customer profile value indicated by <c>customer_id</c>.</summary>
    [JsonProperty("phone_number")]
    public string? PhoneNumber { get; set; }

    /// <summary>The address of the fulfillment recipient. This field is required. If provided, the address overrides the corresponding customer profile value indicated by <c>customer_id</c>.</summary>
    [JsonProperty("address")]
    public Address? Address { get; set; }
}
