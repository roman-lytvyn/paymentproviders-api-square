using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Sort configuration for search results</summary>
public class TransferOrderSort
{
    /// <summary>Field to sort by See TransferOrderSortField for possible values</summary>
    /// <seealso cref="TransferOrderSortField"/>
    [JsonProperty("field")]
    public string? Field { get; set; }

    /// <summary>Sort order direction See SortOrder for possible values</summary>
    /// <seealso cref="SortOrder"/>
    [JsonProperty("order")]
    public string? Order { get; set; }
}
