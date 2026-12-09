using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Sets the sort order of search results.</summary>
public class TimecardSort
{
    /// <summary>The field to sort on. See TimecardSortField for possible values</summary>
    /// <seealso cref="TimecardSortField"/>
    [JsonProperty("field")]
    public string? Field { get; set; }

    /// <summary>The order in which results are returned. Defaults to DESC. See SortOrder for possible values</summary>
    /// <seealso cref="SortOrder"/>
    [JsonProperty("order")]
    public string? Order { get; set; }
}
