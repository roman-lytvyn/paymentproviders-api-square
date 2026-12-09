using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class TerminalRefundQuerySort
{
    /// <summary>The order in which results are listed. - <c>ASC</c> - Oldest to newest. - <c>DESC</c> - Newest to oldest (default).</summary>
    [JsonProperty("sort_order")]
    public string? SortOrder { get; set; }
}
