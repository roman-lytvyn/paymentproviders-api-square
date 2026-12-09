using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a business that sells with Square.</summary>
public class Merchant
{
    /// <summary>The Square-issued ID of the merchant.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The name of the merchant's overall business.</summary>
    [JsonProperty("business_name")]
    public string? BusinessName { get; set; }

    /// <summary>The country code associated with the merchant, in the two-letter format of ISO 3166. For example, <c>US</c> or <c>JP</c>. See Country for possible values</summary>
    /// <seealso cref="Country"/>
    [JsonProperty("country")]
    public string? Country { get; set; }

    /// <summary>The code indicating the language preferences of the merchant, in BCP 47 format. For example, <c>en-US</c> or <c>fr-CA</c>.</summary>
    [JsonProperty("language_code")]
    public string? LanguageCode { get; set; }

    /// <summary>The currency associated with the merchant, in ISO 4217 format. For example, the currency code for US dollars is <c>USD</c>. See Currency for possible values</summary>
    /// <seealso cref="Currency"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>The merchant's status. See MerchantStatus for possible values</summary>
    /// <seealso cref="MerchantStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>The ID of the main <c>Location</c> for this merchant.</summary>
    [JsonProperty("main_location_id")]
    public string? MainLocationId { get; set; }

    /// <summary>The time when the merchant was created, in RFC 3339 format. For more information, see Working with Dates.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }
}
