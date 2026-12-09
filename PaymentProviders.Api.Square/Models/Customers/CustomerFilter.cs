using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents the filtering criteria in a search query that defines how to filter customer profiles returned in SearchCustomers results.</summary>
public class CustomerFilter
{
    /// <summary>A filter to select customers based on their creation source.</summary>
    [JsonProperty("creation_source")]
    public CustomerCreationSourceFilter? CreationSource { get; set; }

    /// <summary>A filter to select customers based on when they were created.</summary>
    [JsonProperty("created_at")]
    public TimeRange? CreatedAt { get; set; }

    /// <summary>A filter to select customers based on when they were last updated.</summary>
    [JsonProperty("updated_at")]
    public TimeRange? UpdatedAt { get; set; }

    /// <summary>A filter to select customers by their email address visible to the seller. This filter is case-insensitive. For exact matching, this filter causes the search to return customer profiles whose <c>email_address</c> field value are identical to the email address provided in the query. For fuzzy matching, this filter causes the search to return customer profiles whose <c>email_address</c> field value has a token-wise partial match against the filtering expression in the query. For example, with <c>Steven gmail</c> provided in a search query, the search returns customers whose email address is <c>steven.johnson@gmail.com</c> or <c>mygmail@stevensbakery.com</c>. Square removes any punctuation (including periods (.), underscores (_), and the @ symbol) and tokenizes the email addresses on spaces. A match is found if a tokenized email address contains all the tokens in the search query, irrespective of the token order.</summary>
    [JsonProperty("email_address")]
    public CustomerTextFilter? EmailAddress { get; set; }

    /// <summary>A filter to select customers by their phone numbers visible to the seller. For exact matching, this filter returns customers whose phone number matches the specified query expression. The number in the query must be of an E.164-compliant form. In particular, it must include the leading <c>+</c> sign followed by a country code and then a subscriber number. For example, the standard E.164 form of a US phone number is <c>+12062223333</c> and an E.164-compliant variation is <c>+1 (206) 222-3333</c>. To match the query expression, stored customer phone numbers are converted to the standard E.164 form. For fuzzy matching, this filter returns customers whose phone number matches the token or tokens provided in the query expression. For example, with <c>415</c> provided in a search query, the search returns customers with the phone numbers <c>+1-415-212-1200</c>, <c>+1-212-415-1234</c>, and <c>+1 (551) 234-1567</c>. Similarly, a search query of <c>415 123</c> returns customers with the phone numbers <c>+1-212-415-1234</c> and <c>+1 (551) 234-1567</c> but not <c>+1-212-415-1200</c>. A match is found if a tokenized phone number contains all the tokens in the search query, irrespective of the token order.</summary>
    [JsonProperty("phone_number")]
    public CustomerTextFilter? PhoneNumber { get; set; }

    /// <summary>A filter to select customers by their reference IDs. This filter is case-insensitive. Exact matching of a customer's reference ID against a query's reference ID is evaluated as an exact match between two strings, character by character in the given order. Fuzzy matching of stored reference IDs against queried reference IDs works exactly the same as fuzzy matching on email addresses. Non-alphanumeric characters are replaced by spaces to tokenize stored and queried reference IDs. A match is found if a tokenized stored reference ID contains all tokens specified in any order in the query. For example, a query of <c>NYC M</c> matches customer profiles with the <c>reference_id</c> value of <c>NYC_M_35_JOHNSON</c> and <c>NYC_27_MURRAY</c>.</summary>
    [JsonProperty("reference_id")]
    public CustomerTextFilter? ReferenceId { get; set; }

    /// <summary>A filter to select customers based on the groups they belong to. Group membership is controlled by sellers and developers. The <c>group_ids</c> filter has the following syntax: You can use any combination of the <c>any</c>, <c>all</c>, and <c>none</c> fields in the filter. With <c>any</c>, the search returns customers in groups <c>a</c> or <c>b</c> or any other group specified in the list. With <c>all</c>, the search returns customers in groups <c>1</c> and <c>2</c> and all other groups specified in the list. With <c>none</c>, the search returns customers not in groups <c>i</c> or <c>ii</c> or any other group specified in the list. If any of the search conditions are not met, including when an invalid or non-existent group ID is provided, the result is an empty object (<c>{}</c>).</summary>
    [JsonProperty("group_ids")]
    public FilterValue? GroupIds { get; set; }

    /// <summary>A filter to select customers based on one or more custom attributes. This filter can contain up to 10 custom attribute filters. Each custom attribute filter specifies filtering criteria for a target custom attribute. If multiple custom attribute filters are provided, they are combined as an <c>AND</c> operation. To be valid for a search, the custom attributes must be visible to the requesting application. For more information, including example queries, see Search by custom attribute. Square returns matching customer profiles, which do not contain custom attributes. To retrieve customer-related custom attributes, use the Customer Custom Attributes API. For example, you can call RetrieveCustomerCustomAttribute using a customer ID from the result set.</summary>
    [JsonProperty("custom_attribute")]
    public CustomerCustomAttributeFilters? CustomAttribute { get; set; }

    /// <summary>A filter to select customers based on the segments they belong to. Segment membership is dynamic and adjusts automatically based on whether customers meet the segment criteria. You can provide up to three segment IDs in the filter, using any combination of the <c>all</c>, <c>any</c>, and <c>none</c> fields. For the following example, the results include customers who belong to both segment A and segment B but do not belong to segment C. If an invalid or non-existent segment ID is provided in the filter, Square stops processing the request and returns a <c>400 BAD_REQUEST</c> error that includes the segment ID.</summary>
    [JsonProperty("segment_ids")]
    public FilterValue? SegmentIds { get; set; }
}
