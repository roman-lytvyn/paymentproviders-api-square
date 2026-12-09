using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class TerminalRefundQuery
{
    /// <summary>The filter for the Terminal refund query.</summary>
    [JsonProperty("filter")]
    public TerminalRefundQueryFilter? Filter { get; set; }

    /// <summary>The sort order for the Terminal refund query.</summary>
    [JsonProperty("sort")]
    public TerminalRefundQuerySort? Sort { get; set; }
}
