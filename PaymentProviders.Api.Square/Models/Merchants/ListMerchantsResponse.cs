using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>The response object returned by the ListMerchant endpoint.</summary>
public class ListMerchantsResponse
{
    /// <summary>Information on errors encountered during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The requested <c>Merchant</c> entities.</summary>
    [JsonProperty("merchant")]
    public List<Merchant>? Merchant { get; set; }

    /// <summary>If the response is truncated, the cursor to use in next request to fetch next set of objects.</summary>
    [JsonProperty("cursor")]
    public long? Cursor { get; set; }
}
