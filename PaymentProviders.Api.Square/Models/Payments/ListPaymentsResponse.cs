using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Defines the response returned by ListPayments.</summary>
public class ListPaymentsResponse
{
    /// <summary>Information about errors encountered during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }

    /// <summary>The requested list of payments.</summary>
    [JsonProperty("payments")]
    public List<Payment>? Payments { get; set; }

    /// <summary>The pagination cursor to be used in a subsequent request. If empty, this is the final response. For more information, see Pagination.</summary>
    [JsonProperty("cursor")]
    public string? Cursor { get; set; }
}
