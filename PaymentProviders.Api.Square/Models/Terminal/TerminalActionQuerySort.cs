using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class TerminalActionQuerySort
{
    /// <summary>The order in which results are listed. - <c>ASC</c> - Oldest to newest. - <c>DESC</c> - Newest to oldest (default). See SortOrder for possible values</summary>
    /// <seealso cref="SortOrder"/>
    [JsonProperty("sort_order")]
    public string? SortOrder { get; set; }
}
