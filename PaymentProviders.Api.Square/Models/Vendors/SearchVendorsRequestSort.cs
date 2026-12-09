using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines a sorter used to sort results from SearchVendors.</summary>
public class SearchVendorsRequestSort
{
    /// <summary>Specifies the sort key to sort the returned vendors. See Field for possible values</summary>
    /// <seealso cref="SearchVendorsRequestSortField"/>
    [JsonProperty("field")]
    public string? Field { get; set; }

    /// <summary>Specifies the sort order for the returned vendors. See SortOrder for possible values</summary>
    /// <seealso cref="SortOrder"/>
    [JsonProperty("order")]
    public string? Order { get; set; }
}
