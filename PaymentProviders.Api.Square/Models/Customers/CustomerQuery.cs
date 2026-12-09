using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents filtering and sorting criteria for a SearchCustomers request.</summary>
public class CustomerQuery
{
    /// <summary>The filtering criteria for the search query. A query can contain multiple filters in any combination. Multiple filters are combined as <c>AND</c> statements. __Note:__ Combining multiple filters as <c>OR</c> statements is not supported. Instead, send multiple single-filter searches and join the result sets.</summary>
    [JsonProperty("filter")]
    public CustomerFilter? Filter { get; set; }

    /// <summary>Sorting criteria for query results. The default behavior is to sort customers alphabetically by <c>given_name</c> and <c>family_name</c>.</summary>
    [JsonProperty("sort")]
    public CustomerSort? Sort { get; set; }
}
