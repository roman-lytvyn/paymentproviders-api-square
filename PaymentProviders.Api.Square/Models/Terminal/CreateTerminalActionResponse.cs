using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

public class CreateTerminalActionResponse
{
    /// <summary>Information on errors encountered during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The created <c>TerminalAction</c></summary>
    [JsonProperty("action")]
    public TerminalAction? Action { get; set; }
}
