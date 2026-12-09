using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class GetTerminalCheckoutResponse
{
    /// <summary>Information about errors encountered during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The requested <c>TerminalCheckout</c>.</summary>
    [JsonProperty("checkout")]
    public TerminalCheckout? Checkout { get; set; }
}
