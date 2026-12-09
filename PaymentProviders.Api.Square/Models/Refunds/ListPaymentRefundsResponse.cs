using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines the response returned by ListPaymentRefunds. Either <c>errors</c> or <c>refunds</c> is present in a given response (never both).</summary>
public class ListPaymentRefundsResponse
{
    /// <summary>Information about errors encountered during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The list of requested refunds.</summary>
    [JsonProperty("refunds")]
    public List<PaymentRefund>? Refunds { get; set; }

    /// <summary>The pagination cursor to be used in a subsequent request. If empty, this is the final response. For more information, see Pagination.</summary>
    [JsonProperty("cursor")]
    public string? Cursor { get; set; }
}
