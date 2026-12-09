using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a Square customer profile in the Customer Directory of a Square seller.</summary>
public class Customer
{
    /// <summary>A unique Square-assigned ID for the customer profile. If you need this ID for an API request, use the ID returned when you created the customer profile or call the SearchCustomers or ListCustomers endpoint.</summary>
    [JsonProperty("id")]
    public string? Id { get; set; }

    /// <summary>The timestamp when the customer profile was created, in RFC 3339 format.</summary>
    [JsonProperty("created_at")]
    public string? CreatedAt { get; set; }

    /// <summary>The timestamp when the customer profile was last updated, in RFC 3339 format.</summary>
    [JsonProperty("updated_at")]
    public string? UpdatedAt { get; set; }

    /// <summary>The given name (that is, the first name) associated with the customer profile.</summary>
    [JsonProperty("given_name")]
    public string? GivenName { get; set; }

    /// <summary>The family name (that is, the last name) associated with the customer profile.</summary>
    [JsonProperty("family_name")]
    public string? FamilyName { get; set; }

    /// <summary>A nickname for the customer profile.</summary>
    [JsonProperty("nickname")]
    public string? Nickname { get; set; }

    /// <summary>A business name associated with the customer profile.</summary>
    [JsonProperty("company_name")]
    public string? CompanyName { get; set; }

    /// <summary>The email address associated with the customer profile.</summary>
    [JsonProperty("email_address")]
    public string? EmailAddress { get; set; }

    /// <summary>The physical address associated with the customer profile.</summary>
    [JsonProperty("address")]
    public Address? Address { get; set; }

    /// <summary>The phone number associated with the customer profile.</summary>
    [JsonProperty("phone_number")]
    public string? PhoneNumber { get; set; }

    /// <summary>The birthday associated with the customer profile, in <c>YYYY-MM-DD</c> format. For example, <c>1998-09-21</c> represents September 21, 1998, and <c>0000-09-21</c> represents September 21 (without a birth year).</summary>
    [JsonProperty("birthday")]
    public string? Birthday { get; set; }

    /// <summary>An optional second ID used to associate the customer profile with an entity in another system.</summary>
    [JsonProperty("reference_id")]
    public string? ReferenceId { get; set; }

    /// <summary>A custom note associated with the customer profile.</summary>
    [JsonProperty("note")]
    public string? Note { get; set; }

    /// <summary>Represents general customer preferences.</summary>
    [JsonProperty("preferences")]
    public CustomerPreferences? Preferences { get; set; }

    /// <summary>The method used to create the customer profile. See CustomerCreationSource for possible values</summary>
    /// <seealso cref="CustomerCreationSource"/>
    [JsonProperty("creation_source")]
    public string? CreationSource { get; set; }

    /// <summary>The IDs of customer groups the customer belongs to.</summary>
    [JsonProperty("group_ids")]
    public List<string>? GroupIds { get; set; }

    /// <summary>The IDs of customer segments the customer belongs to.</summary>
    [JsonProperty("segment_ids")]
    public List<string>? SegmentIds { get; set; }

    /// <summary>The Square-assigned version number of the customer profile. The version number is incremented each time an update is committed to the customer profile, except for changes to customer segment membership.</summary>
    [JsonProperty("version")]
    public long? Version { get; set; }

    /// <summary>The tax ID associated with the customer profile. This field is present only for customers of sellers in EU countries or the United Kingdom. For more information, see Customer tax IDs.</summary>
    [JsonProperty("tax_ids")]
    public CustomerTaxIds? TaxIds { get; set; }
}
