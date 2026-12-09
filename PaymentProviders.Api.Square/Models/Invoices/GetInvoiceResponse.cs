using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Describes a <c>GetInvoice</c> response.</summary>
public class GetInvoiceResponse
{
    /// <summary>The invoice requested.</summary>
    [JsonProperty("invoice")]
    public Invoice? Invoice { get; set; }

    /// <summary>Information about errors encountered during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
