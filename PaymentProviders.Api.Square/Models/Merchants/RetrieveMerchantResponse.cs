using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>The response object returned by the RetrieveMerchant endpoint.</summary>
public class RetrieveMerchantResponse
{
    /// <summary>Information on errors encountered during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The requested <c>Merchant</c> object.</summary>
    [JsonProperty("merchant")]
    public Merchant? Merchant { get; set; }
}
