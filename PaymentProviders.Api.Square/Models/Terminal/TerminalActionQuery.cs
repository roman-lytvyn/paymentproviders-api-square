using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class TerminalActionQuery
{
    /// <summary>Options for filtering returned <c>TerminalAction</c>s</summary>
    [JsonProperty("filter")]
    public TerminalActionQueryFilter? Filter { get; set; }

    /// <summary>Option for sorting returned <c>TerminalAction</c> objects.</summary>
    [JsonProperty("sort")]
    public TerminalActionQuerySort? Sort { get; set; }
}
