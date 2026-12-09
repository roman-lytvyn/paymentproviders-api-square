using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents one of a business' locations.</summary>
public class Location
{
    /// <summary>A short generated string of letters and numbers that uniquely identifies this location instance.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The name of the location. This information appears in the Seller Dashboard as the nickname. A location name must be unique within a seller account.</summary>
    [JsonProperty("name")]
    public string? Name { get; set; }

    /// <summary>The physical address of the location.</summary>
    [JsonProperty("address")]
    public Address? Address { get; set; }

    /// <summary>The IANA time zone identifier for the time zone of the location. For example, <c>America/Los_Angeles</c>.</summary>
    [JsonProperty("timezone")]
    public string? Timezone { get; set; }

    /// <summary>The Square features that are enabled for the location. See LocationCapability for possible values. See LocationCapability for possible values</summary>
    /// <seealso cref="LocationCapability"/>
    [JsonProperty("capabilities")]
    public List<string>? Capabilities { get; set; }

    /// <summary>The status of the location. See LocationStatus for possible values</summary>
    /// <seealso cref="LocationStatus"/>
    [JsonProperty("status")]
    public string? Status { get; set; }

    /// <summary>The time when the location was created, in RFC 3339 format. For more information, see Working with Dates.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>The ID of the merchant that owns the location.</summary>
    [JsonProperty("merchant_id")]
    public string? MerchantId { get; set; }

    /// <summary>The country of the location, in the two-letter format of ISO 3166. For example, <c>US</c> or <c>JP</c>. See Country for possible values. See Country for possible values</summary>
    /// <seealso cref="Country"/>
    [JsonProperty("country")]
    public string? Country { get; set; }

    /// <summary>The language associated with the location, in BCP 47 format. For more information, see Language Preferences.</summary>
    [JsonProperty("language_code")]
    public string? LanguageCode { get; set; }

    /// <summary>The currency used for all transactions at this location, in ISO 4217 format. For example, the currency code for US dollars is <c>USD</c>. See Currency for possible values. See Currency for possible values</summary>
    /// <seealso cref="Currency"/>
    [JsonProperty("currency")]
    public string? Currency { get; set; }

    /// <summary>The phone number of the location. For example, <c>+1 855-700-6000</c>.</summary>
    [JsonProperty("phone_number")]
    public string? PhoneNumber { get; set; }

    /// <summary>The name of the location's overall business. This name is present on receipts and other customer-facing branding, and can be changed no more than three times in a twelve-month period.</summary>
    [JsonProperty("business_name")]
    public string? BusinessName { get; set; }

    /// <summary>The type of the location. See LocationType for possible values</summary>
    /// <seealso cref="LocationType"/>
    [JsonProperty("type")]
    public string? Type { get; set; }

    /// <summary>The website URL of the location. For example, <c>https://squareup.com</c>.</summary>
    [JsonProperty("website_url")]
    public string? WebsiteUrl { get; set; }

    /// <summary>The hours of operation for the location.</summary>
    [JsonProperty("business_hours")]
    public BusinessHours? BusinessHours { get; set; }

    /// <summary>The email address of the location. This can be unique to the location and is not always the email address for the business owner or administrator.</summary>
    [JsonProperty("business_email")]
    public string? BusinessEmail { get; set; }

    /// <summary>The description of the location. For example, <c>Main Street location</c>.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }

    /// <summary>The Twitter username of the location without the '@' symbol. For example, <c>Square</c>.</summary>
    [JsonProperty("twitter_username")]
    public string? TwitterUsername { get; set; }

    /// <summary>The Instagram username of the location without the '@' symbol. For example, <c>square</c>.</summary>
    [JsonProperty("instagram_username")]
    public string? InstagramUsername { get; set; }

    /// <summary>The Facebook profile URL of the location. The URL should begin with 'facebook.com/'. For example, <c>https://www.facebook.com/square</c>.</summary>
    [JsonProperty("facebook_url")]
    public string? FacebookUrl { get; set; }

    /// <summary>The physical coordinates (latitude and longitude) of the location.</summary>
    [JsonProperty("coordinates")]
    public Coordinates? Coordinates { get; set; }

    /// <summary>The URL of the logo image for the location. When configured in the Seller Dashboard (Receipts section), the logo appears on transactions (such as receipts and invoices) that Square generates on behalf of the seller. This image should have a roughly square (1:1) aspect ratio and should be at least 200x200 pixels.</summary>
    [JsonProperty("logo_url")]
    public string? LogoUrl { get; set; }

    /// <summary>The URL of the Point of Sale background image for the location.</summary>
    [JsonProperty("pos_background_url")]
    public string? PosBackgroundUrl { get; set; }

    /// <summary>A four-digit number that describes the kind of goods or services sold at the location. The merchant category code (MCC) of the location as standardized by ISO 18245. For example, <c>5045</c>, for a location that sells computer goods and software.</summary>
    [JsonProperty("mcc")]
    public string? Mcc { get; set; }

    /// <summary>The URL of a full-format logo image for the location. When configured in the Seller Dashboard (Receipts section), the logo appears on transactions (such as receipts and invoices) that Square generates on behalf of the seller. This image can be wider than it is tall and should be at least 1280x648 pixels.</summary>
    [JsonProperty("full_format_logo_url")]
    public string? FullFormatLogoUrl { get; set; }

    /// <summary>The tax IDs for this location.</summary>
    [JsonProperty("tax_ids")]
    public TaxIds? TaxIds { get; set; }

    /// <summary>The custom text that appears on receipts issued for this location. This text can also be configured in the Seller Dashboard (Receipts section).</summary>
    [JsonProperty("custom_receipt_text")]
    public string? CustomReceiptText { get; set; }

    /// <summary>The return policy that appears on receipts issued for this location. This text can also be configured in the Seller Dashboard (Receipts section).</summary>
    [JsonProperty("return_policy")]
    public string? ReturnPolicy { get; set; }
}
