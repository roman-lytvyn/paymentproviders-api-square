using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class BatchRetrieveInventoryChangesSort
{
    /// <summary>The field to sort inventory changes by. See Field for possible values</summary>
    [JsonProperty("field")]
    public string? Field { get; set; }

    /// <summary>The order to sort inventory changes by. See SortOrder for possible values</summary>
    /// <seealso cref="SortOrder"/>
    [JsonProperty("order")]
    public string? Order { get; set; }
}
