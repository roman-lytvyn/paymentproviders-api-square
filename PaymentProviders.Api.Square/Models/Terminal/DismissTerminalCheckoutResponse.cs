using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class DismissTerminalCheckoutResponse
{
    /// <summary>Information on errors encountered during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>Current state of the checkout to be dismissed.</summary>
    [JsonProperty("checkout")]
    public TerminalCheckout? Checkout { get; set; }
}
