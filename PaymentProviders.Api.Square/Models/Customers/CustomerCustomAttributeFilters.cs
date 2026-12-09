using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>The custom attribute filters in a set of customer filters used in a search query. Use this filter to search based on custom attributes that are assigned to customer profiles. For more information, see Search by custom attribute.</summary>
public class CustomerCustomAttributeFilters
{
    /// <summary>The custom attribute filters. Each filter must specify <c>key</c> and include the <c>filter</c> field with a type-specific filter, the <c>updated_at</c> field, or both. The provided keys must be unique within the list of custom attribute filters.</summary>
    [JsonProperty("filters")]
    public List<CustomerCustomAttributeFilter>? Filters { get; set; }
}
