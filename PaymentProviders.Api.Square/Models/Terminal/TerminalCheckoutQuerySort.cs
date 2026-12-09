using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class TerminalCheckoutQuerySort
{
    /// <summary>The order in which results are listed. Default: <c>DESC</c> See SortOrder for possible values</summary>
    /// <seealso cref="SortOrder"/>
    [JsonProperty("sort_order")]
    public string? SortOrder { get; set; }
}
