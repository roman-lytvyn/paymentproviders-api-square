using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>The custom attribute filter. Use this filter in a set of custom attribute filters to search based on the value or last updated date of a customer-related custom attribute.</summary>
public class CustomerCustomAttributeFilter
{
    /// <summary>The <c>key</c> of the custom attribute to filter by. The key is the identifier of the custom attribute (and the corresponding custom attribute definition) and can be retrieved using the Customer Custom Attributes API.</summary>
    [JsonProperty("key")]
    public string? Key { get; set; }

    /// <summary>A filter that corresponds to the data type of the target custom attribute. For example, provide the <c>phone</c> filter to search based on the value of a <c>PhoneNumber</c>-type custom attribute. The data type is specified by the schema field of the custom attribute definition, which can be retrieved using the Customer Custom Attributes API. You must provide this <c>filter</c> field, the <c>updated_at</c> field, or both.</summary>
    [JsonProperty("filter")]
    public CustomerCustomAttributeFilterValue? Filter { get; set; }

    /// <summary>The date range for when the custom attribute was last updated. The date range can include <c>start_at</c>, <c>end_at</c>, or both. Range boundaries are inclusive. Dates are specified as RFC 3339 timestamps. You must provide this <c>updated_at</c> field, the <c>filter</c> field, or both.</summary>
    [JsonProperty("updated_at")]
    public TimeRange? UpdatedAt { get; set; }
}
