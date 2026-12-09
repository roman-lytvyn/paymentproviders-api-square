using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>A response that contains the loyalty program.</summary>
public class RetrieveLoyaltyProgramResponse
{
    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The loyalty program that was requested.</summary>
    [JsonProperty("program")]
    public LoyaltyProgram? Program { get; set; }
}
