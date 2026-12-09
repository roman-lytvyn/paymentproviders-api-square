using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Additional details about Square Account payments.</summary>
public class SquareAccountDetails
{
    /// <summary>Unique identifier for the payment source used for this payment.</summary>
    [JsonProperty("payment_source_token")]
    public string? PaymentSourceToken { get; set; }

    /// <summary>Information about errors encountered during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
