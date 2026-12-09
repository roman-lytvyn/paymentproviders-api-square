using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class TerminalCheckoutQuery
{
    /// <summary>Options for filtering returned <c>TerminalCheckout</c> objects.</summary>
    [JsonProperty("filter")]
    public TerminalCheckoutQueryFilter? Filter { get; set; }

    /// <summary>Option for sorting returned <c>TerminalCheckout</c> objects.</summary>
    [JsonProperty("sort")]
    public TerminalCheckoutQuerySort? Sort { get; set; }
}
