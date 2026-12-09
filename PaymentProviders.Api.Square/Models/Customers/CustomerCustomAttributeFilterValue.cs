using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>A type-specific filter used in a custom attribute filter to search based on the value of a customer-related custom attribute.</summary>
public class CustomerCustomAttributeFilterValue
{
    /// <summary>A filter for a query based on the value of an <c>Email</c>-type custom attribute. This filter is case-insensitive and can include <c>exact</c> or <c>fuzzy</c>, but not both. For an <c>exact</c> match, provide the complete email address. For a <c>fuzzy</c> match, provide a query expression containing one or more query tokens to match against the email address. Square removes any punctuation (including periods (.), underscores (_), and the @ symbol) and tokenizes the email addresses on spaces. A match is found if a tokenized email address contains all the tokens in the search query, irrespective of the token order. For example, <c>Steven gmail</c> matches steven.jones@gmail.com and mygmail@stevensbakery.com.</summary>
    [JsonProperty("email")]
    public CustomerTextFilter? Email { get; set; }

    /// <summary>A filter for a query based on the value of a <c>PhoneNumber</c>-type custom attribute. This filter is case-insensitive and can include <c>exact</c> or <c>fuzzy</c>, but not both. For an <c>exact</c> match, provide the complete phone number. This is always an E.164-compliant phone number that starts with the + sign followed by the country code and subscriber number. For example, the format for a US phone number is +12061112222. For a <c>fuzzy</c> match, provide a query expression containing one or more query tokens to match against the phone number. Square removes any punctuation and tokenizes the expression on spaces. A match is found if a tokenized phone number contains all the tokens in the search query, irrespective of the token order. For example, <c>415 123 45</c> is tokenized to <c>415</c>, <c>123</c>, and <c>45</c>, which matches +14151234567 and +12345674158, but does not match +1234156780. Similarly, the expression <c>415</c> matches +14151234567, +12345674158, and +1234156780.</summary>
    [JsonProperty("phone")]
    public CustomerTextFilter? Phone { get; set; }

    /// <summary>A filter for a query based on the value of a <c>String</c>-type custom attribute. This filter is case-insensitive and can include <c>exact</c> or <c>fuzzy</c>, but not both. For an <c>exact</c> match, provide the complete string. For a <c>fuzzy</c> match, provide a query expression containing one or more query tokens in any order that contain complete words to match against the string. Square tokenizes the expression using a grammar-based tokenizer. For example, the expressions <c>quick brown</c>, <c>brown quick</c>, and <c>quick fox</c> match "The quick brown fox jumps over the lazy dog". However, <c>quick foxes</c> and <c>qui</c> do not match.</summary>
    [JsonProperty("text")]
    public CustomerTextFilter? Text { get; set; }

    /// <summary>A filter for a query based on the display name for a <c>Selection</c>-type custom attribute value. This filter is case-sensitive and can contain <c>any</c>, <c>all</c>, or both. The <c>none</c> condition is not supported. Provide the display name of each item that you want to search for. To find the display names for the selection, use the Customer Custom Attributes API to retrieve the corresponding custom attribute definition and then check the <c>schema.items.names</c> field. For more information, see Search based on selection. Note that when a <c>Selection</c>-type custom attribute is assigned to a customer profile, the custom attribute value is a list of one or more UUIDs (sourced from the <c>schema.items.enum</c> field) that map to the item names. These UUIDs are unique per seller.</summary>
    [JsonProperty("selection")]
    public FilterValue? Selection { get; set; }

    /// <summary>A filter for a query based on the value of a <c>Date</c>-type custom attribute. Provide a date range for this filter using <c>start_at</c>, <c>end_at</c>, or both. Range boundaries are inclusive. Dates can be specified in <c>YYYY-MM-DD</c> format or as RFC 3339 timestamps.</summary>
    [JsonProperty("date")]
    public TimeRange? Date { get; set; }

    /// <summary>A filter for a query based on the value of a <c>Number</c>-type custom attribute, which can be an integer or a decimal with up to 5 digits of precision. Provide a numerical range for this filter using <c>start_at</c>, <c>end_at</c>, or both. Range boundaries are inclusive. Numbers are specified as decimals or integers. The absolute value of range boundaries must not exceed <c>(2^63-1)/10^5</c>, or 92233720368547.</summary>
    [JsonProperty("number")]
    public FloatNumberRange? Number { get; set; }

    /// <summary>A filter for a query based on the value of a <c>Boolean</c>-type custom attribute.</summary>
    [JsonProperty("boolean")]
    public bool? Boolean { get; set; }

    /// <summary>A filter for a query based on the value of an <c>Address</c>-type custom attribute. The filter can include <c>postal_code</c>, <c>country</c>, or both.</summary>
    [JsonProperty("address")]
    public CustomerAddressFilter? Address { get; set; }
}
