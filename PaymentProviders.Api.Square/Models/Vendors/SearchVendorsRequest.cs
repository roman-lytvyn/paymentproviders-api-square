using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents an input into a call to SearchVendors.</summary>
public class SearchVendorsRequest
{
    /// <summary>Specifies a filter used to search for vendors.</summary>
    [JsonProperty("filter")]
    public SearchVendorsRequestFilter? Filter { get; set; }

    /// <summary>Specifies a sorter used to sort the returned vendors.</summary>
    [JsonProperty("sort")]
    public SearchVendorsRequestSort? Sort { get; set; }

    /// <summary>A pagination cursor returned by a previous call to this endpoint. Provide this to retrieve the next set of results for the original query. See the Pagination guide for more information.</summary>
    [JsonProperty("cursor")]
    public string? Cursor { get; set; }
}
