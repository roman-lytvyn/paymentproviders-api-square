using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>A response that includes loyalty accounts that satisfy the search criteria.</summary>
public class SearchLoyaltyAccountsResponse
{
    /// <summary>Any errors that occurred during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The loyalty accounts that met the search criteria, in order of creation date.</summary>
    [JsonProperty("loyalty_accounts")]
    public List<LoyaltyAccount>? LoyaltyAccounts { get; set; }

    /// <summary>The pagination cursor to use in a subsequent request. If empty, this is the final response. For more information, see Pagination.</summary>
    [JsonProperty("cursor")]
    public string? Cursor { get; set; }
}
