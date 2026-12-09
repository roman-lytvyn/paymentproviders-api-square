using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>A response that includes loyalty account created.</summary>
public class CreateLoyaltyAccountResponse
{
    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The newly created loyalty account.</summary>
    [JsonProperty("loyalty_account")]
    public LoyaltyAccount? LoyaltyAccount { get; set; }
}
