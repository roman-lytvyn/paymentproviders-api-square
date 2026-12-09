using Newtonsoft.Json;

namespace PaymentProviders.Api.Square.Models;

/// <summary>Represents a CreateInvoiceAttachment request.</summary>
public class CreateInvoiceAttachmentRequest
{
    /// <summary>A unique string that identifies the <c>CreateInvoiceAttachment</c> request. For more information, see Idempotency.</summary>
    [JsonProperty("idempotency_key")]
    public string? IdempotencyKey { get; set; }

    /// <summary>The description of the attachment to display on the invoice.</summary>
    [JsonProperty("description")]
    public string? Description { get; set; }
}
