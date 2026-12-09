using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Identifies the sort field and sort order.</summary>
public class InvoiceSort
{
    /// <summary>The field to use for sorting. See InvoiceSortField for possible values</summary>
    [JsonProperty("field")]
    public string? Field { get; set; }

    /// <summary>The order to use for sorting the results. See SortOrder for possible values</summary>
    /// <seealso cref="SortOrder"/>
    [JsonProperty("order")]
    public string? Order { get; set; }
}
