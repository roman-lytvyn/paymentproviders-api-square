using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>A response that includes the loyalty account.</summary>
public class RetrieveLoyaltyAccountResponse
{
    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The loyalty account.</summary>
    [JsonProperty("loyalty_account")]
    public LoyaltyAccount? LoyaltyAccount { get; set; }
}
