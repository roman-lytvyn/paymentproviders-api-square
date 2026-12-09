using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents the sorting criteria in a search query that defines how to sort customer profiles returned in SearchCustomers results.</summary>
public class CustomerSort
{
    /// <summary>Indicates the fields to use as the sort key, which is either the default set of fields or <c>created_at</c>. The default value is <c>DEFAULT</c>. See CustomerSortField for possible values</summary>
    /// <seealso cref="CustomerSortField"/>
    [JsonProperty("field")]
    public string? Field { get; set; }

    /// <summary>Indicates the order in which results should be sorted based on the sort field value. Strings use standard alphabetic comparison to determine order. Strings representing numbers are sorted as strings. The default value is <c>ASC</c>. See SortOrder for possible values</summary>
    /// <seealso cref="SortOrder"/>
    [JsonProperty("order")]
    public string? Order { get; set; }
}
