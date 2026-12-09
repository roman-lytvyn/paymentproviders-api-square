using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines the body parameters that can be included in a request to the <c>UpdateCustomer</c> endpoint.</summary>
public class UpdateCustomerRequest
{
    /// <summary>The given name (that is, the first name) associated with the customer profile. The maximum length for this value is 300 characters.</summary>
    [JsonProperty("given_name")]
    public string? GivenName { get; set; }

    /// <summary>The family name (that is, the last name) associated with the customer profile. The maximum length for this value is 300 characters.</summary>
    [JsonProperty("family_name")]
    public string? FamilyName { get; set; }

    /// <summary>A business name associated with the customer profile. The maximum length for this value is 500 characters.</summary>
    [JsonProperty("company_name")]
    public string? CompanyName { get; set; }

    /// <summary>A nickname for the customer profile. The maximum length for this value is 100 characters.</summary>
    [JsonProperty("nickname")]
    public string? Nickname { get; set; }

    /// <summary>The email address associated with the customer profile. The maximum length for this value is 254 characters.</summary>
    [JsonProperty("email_address")]
    public string? EmailAddress { get; set; }

    /// <summary>The physical address associated with the customer profile. Only new or changed fields are required in the request. For maximum length constraints, see Customer addresses. The <c>first_name</c> and <c>last_name</c> fields are ignored if they are present in the request.</summary>
    [JsonProperty("address")]
    public Address? Address { get; set; }

    /// <summary>The phone number associated with the customer profile. The phone number must be valid and can contain 9–16 digits, with an optional <c>+</c> prefix and country code. For more information, see Customer phone numbers.</summary>
    [JsonProperty("phone_number")]
    public string? PhoneNumber { get; set; }

    /// <summary>An optional second ID used to associate the customer profile with an entity in another system. The maximum length for this value is 100 characters.</summary>
    [JsonProperty("reference_id")]
    public string? ReferenceId { get; set; }

    /// <summary>A custom note associated with the customer profile.</summary>
    [JsonProperty("note")]
    public string? Note { get; set; }

    /// <summary>The birthday associated with the customer profile, in <c>YYYY-MM-DD</c> or <c>MM-DD</c> format. For example, specify <c>1998-09-21</c> for September 21, 1998, or <c>09-21</c> for September 21. Birthdays are returned in <c>YYYY-MM-DD</c> format, where <c>YYYY</c> is the specified birth year or <c>0000</c> if a birth year is not specified.</summary>
    [JsonProperty("birthday")]
    public string? Birthday { get; set; }

    /// <summary>The current version of the customer profile. As a best practice, you should include this field to enable optimistic concurrency control. For more information, see Update a customer profile.</summary>
    [JsonProperty("version")]
    public long? Version { get; set; }

    /// <summary>The tax ID associated with the customer profile. This field is available only for customers of sellers in EU countries or the United Kingdom. For more information, see Customer tax IDs.</summary>
    [JsonProperty("tax_ids")]
    public CustomerTaxIds? TaxIds { get; set; }
}
