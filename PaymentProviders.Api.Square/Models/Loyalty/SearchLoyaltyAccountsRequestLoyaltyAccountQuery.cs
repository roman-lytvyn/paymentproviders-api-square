using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>The search criteria for the loyalty accounts.</summary>
public class SearchLoyaltyAccountsRequestLoyaltyAccountQuery
{
    /// <summary>The set of mappings to use in the loyalty account search. This cannot be combined with <c>customer_ids</c>. Max: 30 mappings</summary>
    [JsonProperty("mappings")]
    public List<LoyaltyAccountMapping>? Mappings { get; set; }

    /// <summary>The set of customer IDs to use in the loyalty account search. This cannot be combined with <c>mappings</c>. Max: 30 customer IDs</summary>
    [JsonProperty("customer_ids")]
    public List<string>? CustomerIds { get; set; }
}
