using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a postal address in a country. For more information, see Working with Addresses.</summary>
public class Address
{
    /// <summary>The first line of the address. Fields that start with <c>address_line</c> provide the address's most specific details, like street number, street name, and building name. They do *not* provide less specific details like city, state/province, or country (these details are provided in other fields).</summary>
    [JsonProperty("address_line_1")]
    public string? AddressLine1 { get; set; }

    /// <summary>The second line of the address, if any.</summary>
    [JsonProperty("address_line_2")]
    public string? AddressLine2 { get; set; }

    /// <summary>The third line of the address, if any.</summary>
    [JsonProperty("address_line_3")]
    public string? AddressLine3 { get; set; }

    /// <summary>The city or town of the address. For a full list of field meanings by country, see Working with Addresses.</summary>
    [JsonProperty("locality")]
    public string? Locality { get; set; }

    /// <summary>A civil region within the address's <c>locality</c>, if any.</summary>
    [JsonProperty("sublocality")]
    public string? Sublocality { get; set; }

    /// <summary>A civil region within the address's <c>sublocality</c>, if any.</summary>
    [JsonProperty("sublocality_2")]
    public string? Sublocality2 { get; set; }

    /// <summary>A civil region within the address's <c>sublocality_2</c>, if any.</summary>
    [JsonProperty("sublocality_3")]
    public string? Sublocality3 { get; set; }

    /// <summary>A civil entity within the address's country. In the US, this is the state. For a full list of field meanings by country, see Working with Addresses.</summary>
    [JsonProperty("administrative_district_level_1")]
    public string? AdministrativeDistrictLevel1 { get; set; }

    /// <summary>A civil entity within the address's <c>administrative_district_level_1</c>. In the US, this is the county.</summary>
    [JsonProperty("administrative_district_level_2")]
    public string? AdministrativeDistrictLevel2 { get; set; }

    /// <summary>A civil entity within the address's <c>administrative_district_level_2</c>, if any.</summary>
    [JsonProperty("administrative_district_level_3")]
    public string? AdministrativeDistrictLevel3 { get; set; }

    /// <summary>The address's postal code. For a full list of field meanings by country, see Working with Addresses.</summary>
    [JsonProperty("postal_code")]
    public string? PostalCode { get; set; }

    /// <summary>The address's country, in the two-letter format of ISO 3166. For example, <c>US</c> or <c>FR</c>. See Country for possible values</summary>
    /// <seealso cref="Country"/>
    [JsonProperty("country")]
    public string? Country { get; set; }

    /// <summary>Optional first name when it's representing recipient.</summary>
    [JsonProperty("first_name")]
    public string? FirstName { get; set; }

    /// <summary>Optional last name when it's representing recipient.</summary>
    [JsonProperty("last_name")]
    public string? LastName { get; set; }
}
