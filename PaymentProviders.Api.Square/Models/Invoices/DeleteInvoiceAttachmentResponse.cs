using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a DeleteInvoiceAttachment response.</summary>
public class DeleteInvoiceAttachmentResponse
{
    /// <summary>Information about errors encountered during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
