using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class DismissTerminalActionResponse
{
    /// <summary>Information on errors encountered during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>Current state of the action to be dismissed.</summary>
    [JsonProperty("action")]
    public TerminalAction? Action { get; set; }
}
