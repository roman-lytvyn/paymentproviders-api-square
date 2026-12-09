using System.Collections.Generic;
using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a CreateInvoiceAttachment response.</summary>
public class CreateInvoiceAttachmentResponse
{
    /// <summary>Metadata about the attachment that was added to the invoice.</summary>
    [JsonProperty("attachment")]
    public InvoiceAttachment? Attachment { get; set; }

    /// <summary>Information about errors encountered during the request.</summary>
    [JsonProperty("errors")]
    public List<ErrorDetail>? Errors { get; set; }
}
