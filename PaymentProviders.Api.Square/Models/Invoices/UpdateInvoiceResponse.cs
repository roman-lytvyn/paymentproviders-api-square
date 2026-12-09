using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Describes a <c>UpdateInvoice</c> response.</summary>
public class UpdateInvoiceResponse
{
    /// <summary>The updated invoice.</summary>
    [JsonProperty("invoice")]
    public Invoice? Invoice { get; set; }

    /// <summary>Information about errors encountered during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
