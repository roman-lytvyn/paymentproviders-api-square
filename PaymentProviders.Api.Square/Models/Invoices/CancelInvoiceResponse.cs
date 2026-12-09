using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>The response returned by the <c>CancelInvoice</c> request.</summary>
public class CancelInvoiceResponse
{
    /// <summary>The canceled invoice.</summary>
    [JsonProperty("invoice")]
    public Invoice? Invoice { get; set; }

    /// <summary>Information about errors encountered during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
